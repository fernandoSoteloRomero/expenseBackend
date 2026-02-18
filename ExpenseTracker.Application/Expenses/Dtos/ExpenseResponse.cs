using System;

namespace ExpenseTracker.Application.Expenses.Dtos;

public class ExpenseResponse
{
  public Guid Id { get; set; }
  public decimal Amount { get; set; }
  public DateTime ExpenseDate { get; set; }
  public string? Description { get; set; }

  public Guid CategoryId { get; set; }
  public string CategoryName { get; set; } = null!;

  public Guid PaymentMethodId { get; set; }
  public string PaymentMethodName { get; set; } = null!;

  public Guid CurrencyId { get; set; }
  public string CurrencyCode { get; set; } = null!;
  public string CurrencySymbol { get; set; } = null!;
}
