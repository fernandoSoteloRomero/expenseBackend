using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }
  
  public DbSet<Category> Categories => Set<Category>();
  public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
  public DbSet<Currency> Currencies => Set<Currency>();
  public DbSet<Expense> Expenses => Set<Expense>();


  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
  }

}