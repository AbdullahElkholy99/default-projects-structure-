namespace MedRepTracking.Core.Features.Users.Commands.ResetUserPassword;

using MedRepTracking.Core.Authorization;
using MedRepTracking.Core.Common;
using MedRepTracking.Entities.Models.Permissions;

[Authorize(Permissions = Permissions.Users.ResetPassword)]
public sealed record ResetUserPasswordCommand(Guid Id, string NewPassword, string ConfirmPassword) : ICommand;