namespace MedRepTracking.Core.Features.Auth.Commands.ResetPassword;

using MedRepTracking.Core.Common;

public sealed record ResetPasswordCommand(string Token, string NewPassword, string ConfirmPassword) : ICommand;