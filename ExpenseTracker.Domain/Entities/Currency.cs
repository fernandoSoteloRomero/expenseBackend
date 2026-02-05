using System;

namespace ExpenseTracker.Domain.Entities;

public class Currency
{
  public Guid Id { get; private set; }

  public string Code { get; private set; } = null!;
  public string Name { get; private set; } = null!;
  public string Symbol { get; private set; } = null!;

  private Currency() { }

  public Currency(string code, string name, string symbol)
  {
    Id = Guid.NewGuid();
    Code = code;
    Name = name;
    Symbol = symbol;
  }
}
