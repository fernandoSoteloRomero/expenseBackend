using System;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Categories;

public interface ICategoryService
{
  Task<Guid> CreateCategoryAsync(string name, string? description);
  Task<IEnumerable<Category>> GetAllCategoriesAsync();
  Task<Category?> GetCategoryByIdAsync(Guid id);
  Task UpdateCategoryAsync(Guid id, string name, string? description);
  Task DeleteCategoryAsync(Guid id);
}
