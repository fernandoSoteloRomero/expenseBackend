using System;
using ExpenseTracker.Application.Common.Paging;
using ExpenseTracker.Application.Expenses.Dtos;

namespace ExpenseTracker.Application.Expenses;

public interface IExpenseService
{
  Task<PagedResult<ExpenseResponse>> GetPagedAsync(string userId, GetExpensesRequest request);

  Task<Guid> CreateAsync(string userId, ExpenseCreateRequest request);

  Task UpdateAsync(string userId, Guid expenseId, ExpenseUpdateRequest request);

  Task DeleteAsync(string userId, Guid expenseId);
}
