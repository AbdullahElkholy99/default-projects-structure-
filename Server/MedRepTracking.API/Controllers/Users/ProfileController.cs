namespace MedRepTracking.API.Controllers.Users;

using MedRepTracking.API.Common;
using MedRepTracking.API.Controllers;
using MedRepTracking.Core.Features.Users.Commands.RemoveProfileImage;
using MedRepTracking.Core.Features.Users.Commands.UpdateProfile;
using MedRepTracking.Core.Features.Users.Commands.UploadProfileImage;
using MedRepTracking.Core.Features.Users.Queries.GetProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfileController : AppControllerBase
{
    /// <summary>Returns the signed-in user's own profile with roles and effective permissions. Requires <c>Profile.ReadOwn</c>.</summary>
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProfileQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Updates the signed-in user's own profile fields. Requires <c>Profile.UpdateOwn</c>.</summary>
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateProfileCommand(request.FirstName, request.LastName, request.PhoneNumber), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Uploads a JPEG, PNG or WebP profile image (multipart form field <c>file</c>, max 5 MB) for the signed-in user.
    /// Requires <c>Profile.UpdateOwn</c>.
    /// </summary>
    [HttpPost("image")]
    public async Task<IActionResult> UploadImage(CancellationToken cancellationToken)
    {
        var file = Request.HasFormContentType ? Request.Form.Files["file"] : null;
        await using var content = file?.OpenReadStream() ?? Stream.Null;

        var upload = file is null
            ? ProfileImageUpload.Empty
            : new ProfileImageUpload(file.FileName, file.ContentType, file.Length, content);

        var result = await _mediator.Send(new UploadProfileImageCommand(upload), cancellationToken);
        return result.ToActionResult(HttpContext);
    }

    /// <summary>Removes the signed-in user's own profile image. Requires <c>Profile.UpdateOwn</c>.</summary>
    [HttpDelete("image")]
    public async Task<IActionResult> RemoveImage(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new RemoveProfileImageCommand(), cancellationToken);
        return result.ToActionResult(HttpContext);
    }
}

/// <summary>Fields accepted when updating the signed-in user's profile.</summary>
public sealed record UpdateProfileRequest(string? FirstName, string? LastName, string? PhoneNumber);
