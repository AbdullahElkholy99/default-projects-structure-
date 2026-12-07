namespace MedRepTracking.Core.Features.Users.Queries.GetUsers;

using MedRepTracking.Core.Abstractions;
using MedRepTracking.Core.Common;
using MedRepTracking.Core.Features.Users.Responses;
using MedRepTracking.Core.Result;
using MediatR;

public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<PagedResult<UserResponse>>>
{
    private readonly IUserRepository _users;

    public GetUsersQueryHandler(IUserRepository users) => _users = users;

    public async Task<Result<PagedResult<UserResponse>>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
    {
        var page = await _users.GetPageAsync(
            query.PageNumber,
            query.PageSize,
            query.Search,
            query.Status,
            query.Role,
            cancellationToken);

        var rolesByUser = await _users.GetRoleNamesForUsersAsync(
            page.Items.Select(user => user.Id),
            cancellationToken);

        var items = page.Items.Select(user => new UserResponse(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Status,
            user.EmailConfirmed,
            user.TwoFactorEnabled,
            user.LastLoginAt,
            rolesByUser.TryGetValue(user.Id, out var roles) ? roles : Array.Empty<string>()))
            .ToList();

        return Result.Success(PagedResult<UserResponse>.Create(items, page.TotalCount, page.PageNumber, page.PageSize));
    }
}
