using System;

namespace ExpenseTracker.Application.Auth;

public class LoginRequest
{
  public string Email { get; set; } = null!;
  public string Password { get; set; } = null!;
}
