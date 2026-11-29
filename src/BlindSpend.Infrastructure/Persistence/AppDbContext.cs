using BlindSpend.Domain.Accounts;
using BlindSpend.Domain.AiExchanges;
using BlindSpend.Domain.Categories;
using BlindSpend.Domain.Transactions;
using Microsoft.EntityFrameworkCore;

namespace BlindSpend.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<CategoryRule> CategoryRules => Set<CategoryRule>();
    public DbSet<MccMapping> MccMappings => Set<MccMapping>();
    public DbSet<AiExchangeLog> AiExchangeLogs => Set<AiExchangeLog>();

    // Mapping lives in one IEntityTypeConfiguration<T> per entity (Configurations folder).
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
