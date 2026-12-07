namespace MedRepTracking.Core.Abstractions;

/// <summary>
/// Time-based one-time password (TOTP) support for two-factor authentication.
/// Implemented in Infrastructure with Otp.NET for codes and QRCoder for the setup image.
/// </summary>
public interface ITotpService
{
    string GenerateSecret();

    bool ValidateCode(string secret, string code);

    /// <summary>Builds the otpauth:// URI used by authenticator apps.</summary>
    string GenerateProvisioningUri(string email, string secret);

    /// <summary>PNG QR code for the provisioning URI, base64-encoded for data URIs.</summary>
    string GenerateQrCodeBase64(string provisioningUri);
}