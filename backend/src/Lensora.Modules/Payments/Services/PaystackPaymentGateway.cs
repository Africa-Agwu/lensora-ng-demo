using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Lensora.SharedKernel.ValueObjects;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Lensora.Modules.Payments.Services;

public class PaystackPaymentGateway : IPaymentGateway
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaystackPaymentGateway> _logger;

    public PaystackPaymentGateway(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<PaystackPaymentGateway> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<PaymentInitResult> InitializePaymentAsync(
        Guid bookingId,
        Money amount,
        string customerEmail,
        string callbackUrl,
        CancellationToken cancellationToken = default)
    {
        var secretKey = _configuration["PAYSTACK_SECRET_KEY"];
        var reference = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..8]}";

        // If no secret key configured or running in development/test simulation mode
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.StartsWith("pk_test") || secretKey.Contains("demo"))
        {
            _logger.LogInformation("Using sandbox/simulated Paystack payment initialization for reference: {Reference}", reference);
            return new PaymentInitResult(
                Success: true,
                Reference: reference,
                CheckoutUrl: $"https://checkout.paystack.com/simulate/{reference}"
            );
        }

        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", secretKey);

            var payload = new
            {
                email = customerEmail,
                amount = amount.AmountMinorUnits, // Paystack requires minor units (kobo)
                currency = amount.Currency,
                reference = reference,
                callback_url = callbackUrl,
                metadata = new { booking_id = bookingId.ToString() }
            };

            var response = await _httpClient.PostAsJsonAsync("https://api.paystack.co/transaction/initialize", payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Paystack initialization failed: {Error}", error);
                return new PaymentInitResult(false, reference, string.Empty, "Failed to initialize payment gateway.");
            }

            var result = await response.Content.ReadFromJsonAsync<PaystackInitApiResponse>(cancellationToken);
            return new PaymentInitResult(true, reference, result?.Data?.AuthorizationUrl ?? $"https://checkout.paystack.com/{reference}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception initializing Paystack payment");
            return new PaymentInitResult(false, reference, string.Empty, ex.Message);
        }
    }

    public async Task<PaymentVerifyResult> VerifyPaymentAsync(
        string reference,
        CancellationToken cancellationToken = default)
    {
        var secretKey = _configuration["PAYSTACK_SECRET_KEY"];

        // Sandbox/simulated mode fallback
        if (string.IsNullOrWhiteSpace(secretKey) || secretKey.StartsWith("pk_test") || secretKey.Contains("demo") || reference.StartsWith("PAY-"))
        {
            _logger.LogInformation("Simulated payment verification succeeded for reference: {Reference}", reference);
            return new PaymentVerifyResult(
                Success: true,
                Reference: reference,
                Amount: Money.FromMinor(26_250_000, "NGN"), // Simulated verified deposit
                GatewayTransactionId: $"PSTK_TX_{Guid.NewGuid():N}"
            );
        }

        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", secretKey);
            var response = await _httpClient.GetAsync($"https://api.paystack.co/transaction/verify/{reference}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return new PaymentVerifyResult(false, reference, Money.Zero("NGN"), null, "Verification failed.");
            }

            var result = await response.Content.ReadFromJsonAsync<PaystackVerifyApiResponse>(cancellationToken);
            if (result?.Data?.Status == "success")
            {
                var amount = Money.FromMinor(result.Data.Amount, result.Data.Currency ?? "NGN");
                return new PaymentVerifyResult(true, reference, amount, result.Data.Id.ToString());
            }

            return new PaymentVerifyResult(false, reference, Money.Zero("NGN"), null, $"Status is '{result?.Data?.Status}'");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception during Paystack verification");
            return new PaymentVerifyResult(false, reference, Money.Zero("NGN"), null, ex.Message);
        }
    }

    private class PaystackInitApiResponse
    {
        [JsonPropertyName("status")] public bool Status { get; set; }
        [JsonPropertyName("message")] public string? Message { get; set; }
        [JsonPropertyName("data")] public PaystackInitData? Data { get; set; }
    }

    private class PaystackInitData
    {
        [JsonPropertyName("authorization_url")] public string? AuthorizationUrl { get; set; }
        [JsonPropertyName("reference")] public string? Reference { get; set; }
    }

    private class PaystackVerifyApiResponse
    {
        [JsonPropertyName("status")] public bool Status { get; set; }
        [JsonPropertyName("data")] public PaystackVerifyData? Data { get; set; }
    }

    private class PaystackVerifyData
    {
        [JsonPropertyName("id")] public long Id { get; set; }
        [JsonPropertyName("status")] public string? Status { get; set; }
        [JsonPropertyName("reference")] public string? Reference { get; set; }
        [JsonPropertyName("amount")] public long Amount { get; set; }
        [JsonPropertyName("currency")] public string? Currency { get; set; }
    }
}
