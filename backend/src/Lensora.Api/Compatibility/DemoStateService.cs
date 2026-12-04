using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Lensora.SharedKernel.Contracts;

namespace Lensora.Api.Compatibility;

public class DemoStateService : IDemoStateService
{
    private readonly JsonNode _initialSeed;
    private readonly JsonObject _defaultClient;
    private readonly ConcurrentDictionary<string, (JsonNode State, DateTime Expires)> _sessions = new();
    private readonly ILogger<DemoStateService> _logger;

    public DemoStateService(IWebHostEnvironment env, ILogger<DemoStateService> logger)
    {
        _logger = logger;
        string seedPath = Path.Combine(AppContext.BaseDirectory, "seed.json");
        if (!File.Exists(seedPath))
        {
            seedPath = Path.Combine(Directory.GetCurrentDirectory(), "server", "seed.json");
        }
        if (!File.Exists(seedPath))
        {
            seedPath = Path.Combine(env.ContentRootPath, "..", "..", "server", "seed.json");
        }

        if (File.Exists(seedPath))
        {
            var json = File.ReadAllText(seedPath);
            _initialSeed = JsonNode.Parse(json)!;
        }
        else
        {
            _logger.LogWarning("seed.json not found at {Path}, creating empty fallback seed.", seedPath);
            _initialSeed = new JsonObject
            {
                ["creatives"] = new JsonArray(),
                ["bookings"] = new JsonArray(),
                ["messages"] = new JsonArray()
            };
        }

        var avatar = _initialSeed["creatives"]?[4]?["avatar"]?.ToString() ?? "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=400&q=80";
        _defaultClient = new JsonObject
        {
            ["id"] = "usr-sophia-reed",
            ["name"] = "Ada Johnson",
            ["role"] = "client",
            ["email"] = "ada@example.test",
            ["avatar"] = avatar
        };
    }

    private JsonNode CreateFreshState()
    {
        var copy = JsonNode.Parse(_initialSeed.ToJsonString())!;
        copy["currentUser"] = JsonNode.Parse(_defaultClient.ToJsonString());
        return copy;
    }

    public JsonNode GetOrCreateSession(string? token, out string activeToken, out bool isNew)
    {
        if (!string.IsNullOrWhiteSpace(token) && _sessions.TryGetValue(token, out var existing) && existing.Expires > DateTime.UtcNow)
        {
            activeToken = token;
            isNew = false;
            return existing.State;
        }

        activeToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        var freshState = CreateFreshState();
        _sessions[activeToken] = (freshState, DateTime.UtcNow.AddDays(7));
        isNew = true;
        return freshState;
    }

    public void SaveSession(string token, JsonNode state)
    {
        _sessions[token] = (state, DateTime.UtcNow.AddDays(7));
    }

    public (bool Success, string? Error, int StatusCode) SwitchRole(string token, string role, string? creativeId, out JsonNode? state)
    {
        state = GetOrCreateSession(token, out var _, out var _);
        var creatives = state["creatives"]?.AsArray();

        if (role == "client")
        {
            state["currentUser"] = JsonNode.Parse(_defaultClient.ToJsonString());
            SaveSession(token, state);
            return (true, null, 200);
        }
        else if (role == "creative")
        {
            JsonNode? chosenCreative = null;
            if (!string.IsNullOrEmpty(creativeId) && creatives != null)
            {
                chosenCreative = creatives.FirstOrDefault(c => c?["id"]?.ToString() == creativeId);
            }
            chosenCreative ??= creatives?.FirstOrDefault();

            if (chosenCreative != null)
            {
                var cId = chosenCreative["id"]?.ToString() ?? "";
                var cName = chosenCreative["name"]?.ToString() ?? "";
                var cAvatar = chosenCreative["avatar"]?.ToString() ?? "";

                state["currentUser"] = new JsonObject
                {
                    ["id"] = cId,
                    ["creativeId"] = cId,
                    ["name"] = cName,
                    ["role"] = "creative",
                    ["avatar"] = cAvatar,
                    ["email"] = "studio@example.test"
                };
                SaveSession(token, state);
                return (true, null, 200);
            }
        }

        return (false, "Unknown demo role", 400);
    }

    public (bool Success, object? Result, string? Error, int StatusCode) CreateBooking(string token, JsonElement body, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        if (currentRole != "client")
            return (false, null, "Switch to the client demo view first", 403);

        string? creativeId = body.TryGetProperty("creativeId", out var cProp) ? cProp.GetString() : null;
        string? packageId = body.TryGetProperty("packageId", out var pProp) ? pProp.GetString() : null;
        string? shootDate = body.TryGetProperty("shootDate", out var dProp) ? dProp.GetString() : null;
        string? address = body.TryGetProperty("address", out var aProp) ? aProp.GetString() : null;
        string? brief = body.TryGetProperty("creativeBrief", out var bProp) ? bProp.GetString() : null;
        string? clientName = body.TryGetProperty("clientName", out var cnProp) ? cnProp.GetString() : null;
        string? clientEmail = body.TryGetProperty("clientEmail", out var ceProp) ? ceProp.GetString() : null;
        string? clientPhone = body.TryGetProperty("clientPhone", out var cpProp) ? cpProp.GetString() : null;

        var creatives = state["creatives"]?.AsArray();
        var creative = creatives?.FirstOrDefault(c => c?["id"]?.ToString() == creativeId);
        if (creative is null)
            return (false, null, "Creative not found", 404);

        var packages = creative["packages"]?.AsArray();
        var package = packages?.FirstOrDefault(p => p?["id"]?.ToString() == packageId);
        if (package is null)
            return (false, null, "Choose a package", 400);

        if (string.IsNullOrWhiteSpace(shootDate) || !Regex.IsMatch(shootDate, @"^\d{4}-\d{2}-\d{2}$"))
            return (false, null, "Enter a valid shoot date", 400);

        if (!DateTime.TryParse(shootDate, out var parsedDate) || parsedDate.ToString("yyyy-MM-dd") != shootDate)
            return (false, null, "Enter a valid shoot date", 400);

        var todayStr = DateTime.UtcNow.ToString("yyyy-MM-dd");
        if (string.CompareOrdinal(shootDate, todayStr) < 0)
            return (false, null, "Choose today or a future date", 400);

        // Check availability schedule
        var acceptingBookings = creative["availabilitySchedule"]?["acceptingBookings"]?.GetValue<bool>() ?? true;
        var blackoutDates = creative["availabilitySchedule"]?["blackoutDates"]?.AsArray()?.Select(d => d?.ToString()) ?? Enumerable.Empty<string?>();
        var workingDays = creative["availabilitySchedule"]?["workingDays"]?.AsArray()?.Select(d => d?.GetValue<int>() ?? -1) ?? Enumerable.Empty<int>();

        int dayOfWeek = (int)parsedDate.DayOfWeek;
        if (!acceptingBookings || blackoutDates.Contains(shootDate) || !workingDays.Contains(dayOfWeek))
            return (false, null, "Creative is unavailable on this date", 409);

        // Check if existing booking exists on this date
        var bookings = state["bookings"]?.AsArray();
        if (bookings != null && bookings.Any(b => b?["creativeId"]?.ToString() == creativeId && b?["shootDate"]?.ToString() == shootDate && b?["status"]?.ToString() != "cancelled"))
            return (false, null, "This creative already has a shoot on this date. Choose another day.", 409);

        if (string.IsNullOrWhiteSpace(clientEmail) || !Regex.IsMatch(clientEmail, @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            return (false, null, "Enter a valid email", 400);

        var cleanPhone = Regex.Replace(clientPhone ?? "", @"[\s-]", "");
        if (string.IsNullOrWhiteSpace(cleanPhone) || !Regex.IsMatch(cleanPhone, @"^(?:\+234|0)[789][01]\d{8}$"))
            return (false, null, "Use a Nigerian phone number, e.g. +2348012345678", 400);

        var id = Guid.NewGuid().ToString();
        var refCode = "LEN-" + id[..8].ToUpperInvariant();
        long price = package["price"]?.GetValue<long>() ?? 0;
        long deposit = (long)Math.Round(price * 0.35);

        var newBookingObj = new JsonObject
        {
            ["id"] = id,
            ["bookingReference"] = refCode,
            ["creativeId"] = creativeId,
            ["creativeName"] = creative["name"]?.ToString() ?? "",
            ["creativeAvatar"] = creative["avatar"]?.ToString() ?? "",
            ["creativeCategory"] = creative["category"]?.ToString() ?? "",
            ["clientId"] = _defaultClient["id"]?.ToString() ?? "usr-sophia-reed",
            ["clientName"] = clientName ?? "Ada",
            ["clientEmail"] = clientEmail,
            ["clientPhone"] = clientPhone,
            ["packageId"] = packageId,
            ["packageName"] = package["name"]?.ToString() ?? "",
            ["packageDuration"] = package["durationHours"]?.GetValue<int>() ?? 1,
            ["selectedAddOns"] = new JsonArray(),
            ["shootDate"] = shootDate,
            ["timeSlot"] = "10:00 AM (WAT)",
            ["location"] = new JsonObject
            {
                ["type"] = "on_location",
                ["city"] = creative["location"]?["city"]?.ToString() ?? "Lagos",
                ["address"] = address ?? "Lagos"
            },
            ["shootType"] = (creative["category"]?.ToString() ?? "General") + " shoot",
            ["creativeBrief"] = brief ?? "",
            ["pricing"] = new JsonObject
            {
                ["basePrice"] = price,
                ["addOnsTotal"] = 0,
                ["serviceFee"] = 0,
                ["tax"] = 0,
                ["depositPaid"] = deposit,
                ["totalAmount"] = price,
                ["balanceRemaining"] = price - deposit,
                ["paymentStatus"] = "deposit_paid"
            },
            ["status"] = "confirmed",
            ["createdAt"] = DateTime.UtcNow.ToString("o"),
            ["timeline"] = new JsonArray
            {
                new JsonObject
                {
                    ["timestamp"] = DateTime.UtcNow.ToString("o"),
                    ["title"] = "Demo booking confirmed",
                    ["description"] = "35% deposit simulated. No money collected.",
                    ["completed"] = true
                }
            }
        };

        bookings?.Insert(0, newBookingObj);
        SaveSession(token, state);

        return (true, newBookingObj, null, 200);
    }

    public (bool Success, string? Error, int StatusCode) UpdateStatus(string token, string bookingId, string status, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        if (currentRole != "creative")
            return (false, "Switch to the creative demo view first", 403);

        var bookings = state["bookings"]?.AsArray();
        var b = bookings?.FirstOrDefault(x => x?["id"]?.ToString() == bookingId);
        if (b is null) return (false, "Booking not found", 404);

        var curCreativeId = state["currentUser"]?["id"]?.ToString();
        if (b["creativeId"]?.ToString() != curCreativeId)
            return (false, "Access denied", 403);

        var curStatus = b["status"]?.ToString();
        var nextStatus = curStatus switch
        {
            "confirmed" => "in_production",
            "in_production" => "gallery_delivered",
            "gallery_delivered" => "completed",
            _ => null
        };

        if (status != nextStatus)
            return (false, "Invalid booking status transition", 400);

        b["status"] = nextStatus;

        var timeline = b["timeline"]?.AsArray();
        timeline?.Add(new JsonObject
        {
            ["timestamp"] = DateTime.UtcNow.ToString("o"),
            ["title"] = nextStatus.Replace('_', ' '),
            ["description"] = "Updated in the demo studio.",
            ["completed"] = true
        });

        if (nextStatus == "gallery_delivered" && b["gallery"] == null)
        {
            var creatives = state["creatives"]?.AsArray();
            var c = creatives?.FirstOrDefault(x => x?["id"]?.ToString() == b["creativeId"]?.ToString());
            var coverImage = c?["coverImage"]?.ToString() ?? "";
            var portfolio = c?["portfolio"]?.AsArray();

            var photos = new JsonArray();
            if (portfolio != null)
            {
                foreach (var p in portfolio)
                {
                    photos.Add(new JsonObject
                    {
                        ["id"] = p?["id"]?.ToString() ?? Guid.NewGuid().ToString(),
                        ["title"] = p?["title"]?.ToString() ?? "Photo",
                        ["url"] = p?["mediaUrl"]?.ToString() ?? "",
                        ["favorite"] = false
                    });
                }
            }

            b["gallery"] = new JsonObject
            {
                ["status"] = "delivered",
                ["title"] = (b["clientName"]?.ToString() ?? "Client") + " — sample gallery",
                ["coverPhoto"] = coverImage,
                ["deliveredAt"] = DateTime.UtcNow.ToString("o"),
                ["photos"] = photos
            };
        }

        SaveSession(token, state);
        return (true, null, 200);
    }

    public (bool Success, string? Error, int StatusCode) SendMessage(string token, string receiverId, string content, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);
        if (string.IsNullOrWhiteSpace(content))
            return (false, "Enter a valid message", 400);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        var currentId = state["currentUser"]?["id"]?.ToString() ?? "";
        var currentName = state["currentUser"]?["name"]?.ToString() ?? "";
        var currentAvatar = state["currentUser"]?["avatar"]?.ToString() ?? "";

        var creatives = state["creatives"]?.AsArray();
        if (currentRole == "client")
        {
            if (creatives == null || !creatives.Any(c => c?["id"]?.ToString() == receiverId))
                return (false, "Unknown recipient", 400);
        }
        else
        {
            if (receiverId != _defaultClient["id"]?.ToString())
                return (false, "Unknown recipient", 400);
        }

        var messages = state["messages"]?.AsArray();
        messages?.Add(new JsonObject
        {
            ["id"] = Guid.NewGuid().ToString(),
            ["senderId"] = currentId,
            ["receiverId"] = receiverId,
            ["senderName"] = currentName,
            ["senderAvatar"] = currentAvatar,
            ["content"] = content.Trim(),
            ["timestamp"] = DateTime.UtcNow.ToString("o"),
            ["isRead"] = false
        });

        SaveSession(token, state);
        return (true, null, 200);
    }

    public (bool Success, string? Error, int StatusCode) UpdateProfile(string token, string creativeId, bool acceptingBookings, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        if (currentRole != "creative")
            return (false, "Switch to the creative demo view first", 403);

        if (state["currentUser"]?["id"]?.ToString() != creativeId)
            return (false, "Access denied", 403);

        var creatives = state["creatives"]?.AsArray();
        var c = creatives?.FirstOrDefault(x => x?["id"]?.ToString() == creativeId);
        if (c is null) return (false, "Creative not found", 404);

        if (c["availabilitySchedule"] is JsonObject schedule)
        {
            schedule["acceptingBookings"] = acceptingBookings;
        }

        SaveSession(token, state);
        return (true, null, 200);
    }

    public (bool Success, string? Error, int StatusCode) ToggleFavorite(string token, string bookingId, string photoId, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        if (currentRole != "client")
            return (false, "Switch to the client demo view first", 403);

        var bookings = state["bookings"]?.AsArray();
        var b = bookings?.FirstOrDefault(x => x?["id"]?.ToString() == bookingId);
        if (b is null) return (false, "Booking not found", 404);

        if (b["clientId"]?.ToString() != state["currentUser"]?["id"]?.ToString())
            return (false, "Access denied", 403);

        var photos = b["gallery"]?["photos"]?.AsArray();
        var photo = photos?.FirstOrDefault(p => p?["id"]?.ToString() == photoId);
        if (photo is null) return (false, "Photo not found", 404);

        bool curFav = photo["favorite"]?.GetValue<bool>() ?? false;
        photo["favorite"] = !curFav;

        SaveSession(token, state);
        return (true, null, 200);
    }

    public (bool Success, string? Error, int StatusCode) SubmitReview(string token, string bookingId, int rating, string comment, out JsonNode state)
    {
        state = GetOrCreateSession(token, out var _, out var _);

        var currentRole = state["currentUser"]?["role"]?.ToString();
        if (currentRole != "client")
            return (false, "Switch to the client demo view first", 403);

        var bookings = state["bookings"]?.AsArray();
        var b = bookings?.FirstOrDefault(x => x?["id"]?.ToString() == bookingId);
        if (b is null) return (false, "Booking not found", 404);

        if (b["clientId"]?.ToString() != state["currentUser"]?["id"]?.ToString())
            return (false, "Access denied", 403);

        var status = b["status"]?.ToString();
        if (status != "gallery_delivered" && status != "completed")
            return (false, "Review after delivery", 400);

        if (rating < 1 || rating > 5)
            return (false, "Choose a rating", 400);

        if (string.IsNullOrWhiteSpace(comment))
            return (false, "Enter a valid review", 400);

        var creatives = state["creatives"]?.AsArray();
        var c = creatives?.FirstOrDefault(x => x?["id"]?.ToString() == b["creativeId"]?.ToString());
        if (c is null) return (false, "Creative not found", 404);

        var reviews = c["reviews"]?.AsArray();
        if (reviews != null && reviews.Any(r => r?["id"]?.ToString() == bookingId))
            return (false, "This booking already has a review", 400);

        reviews?.Add(new JsonObject
        {
            ["id"] = bookingId,
            ["authorName"] = state["currentUser"]?["name"]?.ToString() ?? "Client",
            ["authorAvatar"] = state["currentUser"]?["avatar"]?.ToString() ?? "",
            ["authorRole"] = "Demo client",
            ["rating"] = rating,
            ["date"] = DateTime.UtcNow.ToString("o"),
            ["comment"] = comment.Trim(),
            ["shootType"] = b["shootType"]?.ToString() ?? "Weddings shoot"
        });

        SaveSession(token, state);
        return (true, null, 200);
    }

    public JsonNode Reset(string token)
    {
        var fresh = CreateFreshState();
        SaveSession(token, fresh);
        return fresh;
    }

    public string GetOrCreateToken(string? existingToken, out bool isNew)
    {
        GetOrCreateSession(existingToken, out var activeToken, out isNew);
        return activeToken;
    }

    public string GetOrCreateToken(Microsoft.AspNetCore.Http.HttpContext context, out object state)
    {
        var token = context.Request.Cookies["lensora_session"];
        var node = GetOrCreateSession(token, out var activeToken, out var isNew);
        if (isNew || string.IsNullOrWhiteSpace(token))
        {
            context.Response.Cookies.Append("lensora_session", activeToken, new Microsoft.AspNetCore.Http.CookieOptions
            {
                HttpOnly = true,
                SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax,
                Path = "/",
                MaxAge = TimeSpan.FromDays(7)
            });
        }
        state = node;
        return activeToken;
    }

    (bool Success, object? Result, string? Error, int StatusCode) IDemoStateService.CreateBooking(string token, JsonElement body, out string stateJson)
    {
        var (success, result, error, statusCode) = CreateBooking(token, body, out var state);
        stateJson = state.ToJsonString();
        return (success, result, error, statusCode);
    }

    (bool Success, string? Error, int StatusCode) IDemoStateService.SendMessage(string token, string receiverId, string content, out string stateJson)
    {
        var (success, error, statusCode) = SendMessage(token, receiverId, content, out var state);
        stateJson = state.ToJsonString();
        return (success, error, statusCode);
    }
}
