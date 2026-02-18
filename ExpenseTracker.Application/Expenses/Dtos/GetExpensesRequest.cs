using System;

namespace ExpenseTracker.Application.Expenses.Dtos;

public class GetExpensesRequest
{
  public DateTime? From { get; set; }
  public DateTime? To { get; set; }
  public Guid? CategoryId { get; set; }
  public Guid? PaymentMethodId { get; set; }
  public Guid? CurrencyId { get; set; }

  public int PageNumber { get; set; } = 1;
  public int PageSize { get; set; } = 20;
}
