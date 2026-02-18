using System;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Expenses;

public interface IExpenseRepository
{
  Task<List<Expense>> GetPagedAsync(
      string userId,
      DateTime? from,
      DateTime? to,
      Guid? categoryId,
      Guid? paymentMethodId,
      Guid? currencyId,
      int pageNumber,
      int pageSize);

  Task<long> CountAsync(
    string userId,
    DateTime? from,
    DateTime? to,
    Guid? categoryId,
    Guid? paymentMethodId,
    Guid? currencyId);


  Task<Expense?> GetByIdAsync(Guid id, string userId);

  Task AddAsync(Expense expense);
  Task DeleteAsync(Expense expense);
  Task SaveChangesAsync();
}
