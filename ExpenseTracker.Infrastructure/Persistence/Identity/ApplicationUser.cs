using System;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Infrastructure.Persistence.Identity;

public class ApplicationUser : IdentityUser
{
  public string Name { get; set; } = null!;
  public bool IsActive { get; set; } = true;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
