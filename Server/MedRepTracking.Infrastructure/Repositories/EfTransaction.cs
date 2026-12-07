namespace MedRepTracking.Infrastructure.Repositories;

using MedRepTracking.Core.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;

public sealed class EfTransaction : ITransaction
{
    private readonly IDbContextTransaction _transaction;

    public EfTransaction(IDbContextTransaction transaction) => _transaction = transaction;

    public async Task CommitAsync(CancellationToken cancellationToken = default) =>
        await _transaction.CommitAsync(cancellationToken);

    public async Task RollbackAsync(CancellationToken cancellationToken = default) =>
        await _transaction.RollbackAsync(cancellationToken);

    public async ValueTask DisposeAsync() => await _transaction.DisposeAsync();
}