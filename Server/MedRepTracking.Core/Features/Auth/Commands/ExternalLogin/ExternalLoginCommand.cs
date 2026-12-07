namespace MedRepTracking.Core.Features.Auth.Commands.ExternalLogin;

using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Auth.Responses;

public sealed record ExternalLoginCommand(string Provider, string IdToken, string? Device) : ICommand<LoginResult>;