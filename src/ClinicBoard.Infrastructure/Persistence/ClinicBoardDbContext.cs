using ClinicBoard.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicBoard.Infrastructure.Persistence;

public sealed class ClinicBoardDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ClinicBoardDbContext(DbContextOptions<ClinicBoardDbContext> options) : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<ScreeningCourse> ScreeningCourses => Set<ScreeningCourse>();
    public DbSet<OptionalTest> OptionalTests => Set<OptionalTest>();
    public DbSet<RevenueRecord> RevenueRecords => Set<RevenueRecord>();
    public DbSet<UtilizationRecord> UtilizationRecords => Set<UtilizationRecord>();
    public DbSet<ImportHistory> ImportHistories => Set<ImportHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Organization>().HasIndex(x => x.Name).IsUnique(false);
        builder.Entity<ScreeningCourse>().HasIndex(x => x.Name).IsUnique(false);
        builder.Entity<OptionalTest>().HasIndex(x => x.Name).IsUnique(false);

        builder.Entity<RevenueRecord>().HasIndex(x => x.Date);
        builder.Entity<UtilizationRecord>().HasIndex(x => x.Date);
    }
}

