using System.Text.Json;

namespace Lensora.SharedKernel.Contracts;

public interface IDemoStateService
{
    string GetOrCreateToken(string? existingToken, out bool isNew);
    (bool Success, object? Result, string? Error, int StatusCode) CreateBooking(string token, JsonElement body, out string stateJson);
    (bool Success, string? Error, int StatusCode) SendMessage(string token, string receiverId, string content, out string stateJson);
}
