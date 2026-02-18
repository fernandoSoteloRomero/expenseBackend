using System;
using ExpenseTracker.Application.Common.Paging;
using ExpenseTracker.Application.Expenses.Dtos;
using MapsterMapper;

namespace ExpenseTracker.Application.Expenses;

public class ExpenseService : IExpenseService
{
  private readonly IExpenseRepository _repo;
  private readonly IMapper _mapper;

  public ExpenseService(IExpenseRepository repo, IMapper mapper)
  {
    _repo = repo;
    _mapper = mapper;
  }

  public Task<Guid> CreateAsync(string userId, ExpenseCreateRequest request)
  {
    throw new NotImplementedException();
  }

  public Task DeleteAsync(string userId, Guid expenseId)
  {
    throw new NotImplementedException();
  }

  public async Task<PagedResult<ExpenseResponse>> GetPagedAsync(
    string userId,
    GetExpensesRequest request)
  {
    var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
    var pageSize = request.PageSize <= 0 ? 20 : request.PageSize;
    pageSize = Math.Min(pageSize, 100);

    var total = await _repo.CountAsync(
      userId,
      request.From,
      request.To,
      request.CategoryId,
      request.PaymentMethodId,
      request.CurrencyId);

    var entities = await _repo.GetPagedAsync(
      userId,
      request.From,
      request.To,
      request.CategoryId,
      request.PaymentMethodId,
      request.CurrencyId,
      pageNumber,
      pageSize);

    var items = _mapper.Map<List<ExpenseResponse>>(entities);

    return new PagedResult<ExpenseResponse>
    {
      Items = items,
      PageNumber = pageNumber,
      PageSize = pageSize,
      TotalCount = total
    };
  }

  public Task UpdateAsync(string userId, Guid expenseId, ExpenseUpdateRequest request)
  {
    throw new NotImplementedException();
  }
}
