using System;

namespace ExpenseTracker.Application.Expenses.Dtos;

public class ExpenseUpdateRequest
{
  public Guid? CategoryId { get; set; }
  public Guid? PaymentMethodId { get; set; }
  public Guid? CurrencyId { get; set; }
  public decimal? Amount { get; set; }
  public DateTime? ExpenseDate { get; set; }
  public string? Description { get; set; }
}
