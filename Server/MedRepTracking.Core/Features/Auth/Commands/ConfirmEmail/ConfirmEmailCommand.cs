namespace MedRepTracking.Core.Features.Auth.Commands.ConfirmEmail;

using MedRepTracking.Core.Common;

public sealed record ConfirmEmailCommand(string Token) : ICommand;