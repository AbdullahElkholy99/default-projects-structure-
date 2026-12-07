namespace MedRepTracking.Core.Features.Auth.Commands.ResendEmailConfirmation;

using MedRepTracking.Core.Common;

public sealed record ResendEmailConfirmationCommand(string Email) : ICommand;