using System;

namespace ExpenseTracker.Domain.Entities;

public class Expense
{
  public Guid Id { get; private set; }

  public string UserId { get; private set; }
  public Guid CategoryId { get; private set; }
  public Guid PaymentMethodId { get; private set; }
  public Guid CurrencyId { get; private set; }

  public decimal Amount { get; private set; }
  public string? Description { get; private set; }
  public DateTime ExpenseDate { get; private set; }
  public DateTime CreatedAt { get; private set; }

  private Expense() { }

  public Expense(
      string userId,
      Guid categoryId,
      Guid paymentMethodId,
      Guid currencyId,
      decimal amount,
      DateTime expenseDate,
      string? description = null)
  {
    if (amount <= 0)
      throw new ArgumentException("Amount must be greater than zero");

    Id = Guid.NewGuid();
    UserId = userId;
    CategoryId = categoryId;
    PaymentMethodId = paymentMethodId;
    CurrencyId = currencyId;
    Amount = amount;
    ExpenseDate = expenseDate;
    Description = description;
    CreatedAt = DateTime.UtcNow;
  }

  public void UpdateAmount(decimal amount)
  {
    if (amount <= 0)
      throw new ArgumentException("Amount must be greater than zero");

    Amount = amount;
  }
}
