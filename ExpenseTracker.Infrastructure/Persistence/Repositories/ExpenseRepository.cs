using System;
using ExpenseTracker.Application.Expenses;
using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Persistence.Repositories;

public class ExpenseRepository : IExpenseRepository
{
  private readonly AppDbContext _context;

  public ExpenseRepository(AppDbContext context)
  {
    _context = context;
  }

  private IQueryable<Expense> BaseQuery(string userId)
  {
    return _context.Expenses
        .Where(e => e.UserId == userId)
        .Include(e => e.Category)
        .Include(e => e.PaymentMethod)
        .Include(e => e.Currency);
  }

  private static IQueryable<Expense> ApplyFilters(
      IQueryable<Expense> query,
      DateTime? from,
      DateTime? to,
      Guid? categoryId,
      Guid? paymentMethodId,
      Guid? currencyId)
  {
    if (from.HasValue)
      query = query.Where(e => e.ExpenseDate >= from.Value);

    if (to.HasValue)
      query = query.Where(e => e.ExpenseDate <= to.Value);

    if (categoryId.HasValue)
      query = query.Where(e => e.CategoryId == categoryId.Value);

    if (paymentMethodId.HasValue)
      query = query.Where(e => e.PaymentMethodId == paymentMethodId.Value);

    if (currencyId.HasValue)
      query = query.Where(e => e.CurrencyId == currencyId.Value);

    return query;
  }

  public async Task<List<Expense>> GetPagedAsync(
      string userId,
      DateTime? from,
      DateTime? to,
      Guid? categoryId,
      Guid? paymentMethodId,
      Guid? currencyId,
      int pageNumber,
      int pageSize)
  {
    pageNumber = pageNumber <= 0 ? 1 : pageNumber;
    pageSize = pageSize <= 0 ? 20 : pageSize;
    pageSize = Math.Min(pageSize, 100);

    var query = BaseQuery(userId);
    query = ApplyFilters(query, from, to, categoryId, paymentMethodId, currencyId);

    return await query
        .OrderByDescending(e => e.ExpenseDate)
        .ThenByDescending(e => e.CreatedAt)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .AsNoTracking()
        .ToListAsync();
  }

  public async Task<long> CountAsync(
      string userId,
      DateTime? from,
      DateTime? to,
      Guid? categoryId,
      Guid? paymentMethodId,
      Guid? currencyId)
  {
    // Para contar no necesitas Includes (mejor performance)
    IQueryable<Expense> query = _context.Expenses.Where(e => e.UserId == userId);

    query = ApplyFilters(query, from, to, categoryId, paymentMethodId, currencyId);

    return await query.LongCountAsync();
  }

  public Task<Expense?> GetByIdAsync(Guid id, string userId)
  {
    throw new NotImplementedException();
  }

  public Task AddAsync(Expense expense)
  {
    throw new NotImplementedException();
  }

  public Task DeleteAsync(Expense expense)
  {
    throw new NotImplementedException();
  }

  public Task SaveChangesAsync()
  {
    throw new NotImplementedException();
  }
}
