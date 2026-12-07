namespace MedRepTracking.Core.Features.Auth.Commands.ChangePassword;

using MedRepTracking.Core.Common;

public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword, string ConfirmPassword) : ICommand;