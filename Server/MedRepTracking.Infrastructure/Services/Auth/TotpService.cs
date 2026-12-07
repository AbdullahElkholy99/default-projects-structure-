namespace MedRepTracking.Infrastructure.Services.Auth;

using MedRepTracking.Core.Abstractions;
using OtpNet;
using QRCoder;

/// <summary>
/// TOTP via Otp.NET (SHA-1, 6 digits, 30s window, RFC-adjacent-combination tolerance for
/// clock drift) and QR setup images via QRCoder.
/// </summary>
public sealed class TotpService : ITotpService
{
    private const string Issuer = "MedRepTrackingProject";

    public string GenerateSecret() => Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));

    public bool ValidateCode(string secret, string code)
    {
        try
        {
            var totp = new Totp(Base32Encoding.ToBytes(secret));
            return totp.VerifyTotp(code, out _, VerificationWindow.RfcSpecifiedNetworkDelay);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public string GenerateProvisioningUri(string email, string secret)
    {
        var issuer = Uri.EscapeDataString(Issuer);
        var account = Uri.EscapeDataString(email);

        return $"otpauth://totp/{issuer}:{account}?secret={secret}&issuer={issuer}&algorithm=SHA1&digits=6&period=30";
    }

    public string GenerateQrCodeBase64(string provisioningUri)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(provisioningUri, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(data);

        return Convert.ToBase64String(qrCode.GetGraphic(10));
    }
}