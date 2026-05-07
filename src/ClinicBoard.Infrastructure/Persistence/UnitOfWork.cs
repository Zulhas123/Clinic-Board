using ClinicBoard.Application.Abstractions;

namespace ClinicBoard.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ClinicBoardDbContext _dbContext;

    public UnitOfWork(ClinicBoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);
}

