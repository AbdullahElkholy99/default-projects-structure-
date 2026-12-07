namespace MedRepTracking.Core.Options;

/// <summary>Base URL of the SPA/end-user client, used when composing confirmation/reset links.</summary>
public sealed class ClientOptions
{
    public string BaseUrl { get; set; } = "http://localhost:4200";
}