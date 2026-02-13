using System;

namespace ExpenseTracker.Domain.Entities;

public class PaymentMethod
{
  public Guid Id { get; private set; }

  public string Name { get; private set; } = null!;
  public string? Description { get; private set; }
  public bool IsActive { get; private set; }

  private PaymentMethod() { }

  public PaymentMethod(string name, string? description = null)
  {
    Id = Guid.NewGuid();
    Name = name;
    Description = description;
    IsActive = true;
  }

  public void Update(string name, string? description)
  {
    if (string.IsNullOrWhiteSpace(name))
    {
      throw new ArgumentException("El nombre del método de pago es obligatorio");
    }

    if (name.Length > 100)
    {
      throw new ArgumentException("El nombre del método de pago no puede exceder los 100 caracteres");
    }

    Name = name;
    Description = description;
  }

  public void Deactivate()
  {
    IsActive = false;
  }
}
