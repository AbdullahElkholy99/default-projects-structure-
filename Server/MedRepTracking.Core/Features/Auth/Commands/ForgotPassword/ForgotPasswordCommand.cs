namespace MedRepTracking.Core.Features.Auth.Commands.ForgotPassword;

using MedRepTracking.Core.Common;

public sealed record ForgotPasswordCommand(string Email) : ICommand;