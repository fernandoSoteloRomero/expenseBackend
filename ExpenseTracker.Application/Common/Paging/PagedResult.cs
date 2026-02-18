using System;

namespace ExpenseTracker.Application.Common.Paging;

public class PagedResult<T>
{
  public required IReadOnlyList<T> Items { get; init; }
  public required int PageNumber { get; init; }
  public required int PageSize { get; init; }
  public required long TotalCount { get; init; }
  public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
