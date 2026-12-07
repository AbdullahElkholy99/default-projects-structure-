namespace MedRepTracking.Core.Abstractions;

public sealed record ExternalAuthUser(string Provider, string ProviderKey, string Email, string? Name, string? PictureUrl);