namespace MedRepTracking.Core.Features.Auth.Commands.Register;

using MedRepTracking.Core.Common;

public sealed record RegisterCommand(
    string UserName,
    string Email,
    string Password,
    string ConfirmPassword,
    string? FirstName,
    string? LastName) : ICommand;