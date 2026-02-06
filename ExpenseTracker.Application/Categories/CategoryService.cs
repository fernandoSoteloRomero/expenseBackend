using System;
using ExpenseTracker.Application.Common;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Categories;

public class CategoryService : ICategoryService
{

  private readonly IRepository<Category> _repository;

  public CategoryService(IRepository<Category> repository)
  {
    _repository = repository;
  }

  public async Task<Guid> CreateCategoryAsync(string name, string? description)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      throw new ArgumentException("Nombre de categoria es requerido");
    }

    if (name.Length > 100)
    {
      throw new ArgumentException("Nombre de categoria excede de 100 caracteres");
    }


    var category = new Category(name, description);
    await _repository.AddAsync(category);
    await _repository.SaveChangesAsync();
    return category.Id;
  }

  public async Task DeleteCategoryAsync(Guid id)
  {
    var category = await _repository.GetByIdAsync(id);

    if (category == null)
    {
      throw new Exception("Categoria no encontrada");
    }

    await _repository.DeleteAsync(id);
    await _repository.SaveChangesAsync();
  }

  public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
  {
    return await _repository.GetAllAsync();
  }

  public async Task<Category?> GetCategoryByIdAsync(Guid id)
  {
    return await _repository.GetByIdAsync(id);
  }

  public async Task UpdateCategoryAsync(Guid id, string name, string? description)
  {
    var category = await _repository.GetByIdAsync(id);

    if (category == null)
    {
      throw new Exception("Categoria no encontrada");
    }


    category.Update(name, description);

    await _repository.UpdateAsync(category);
    await _repository.SaveChangesAsync();

  }
}
