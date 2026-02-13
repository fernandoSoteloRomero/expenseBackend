using ExpenseTracker.Application.Common;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.PaymentMethods;

public class PaymentMethodService : IPaymentMethodService
{
  private readonly IRepository<PaymentMethod> _repository;

  public PaymentMethodService(IRepository<PaymentMethod> repository)
  {
    _repository = repository;
  }

  public async Task<Guid> CreatePaymentMethodAsync(string name, string? description)
  {
    if (string.IsNullOrWhiteSpace(name)
       )
    {
      throw new ArgumentException("El nombre del método de pago es obligatorio ");
    }

    if (name.Length > 100)
    {
      throw new ArgumentException("El nombre del método de pago no puede exceder los 100 caracteres");
    }

    var paymentMethod = new PaymentMethod(
      name: name, description: description
    );

    await _repository.AddAsync(paymentMethod);
    await _repository.SaveChangesAsync();
    return paymentMethod.Id;
  }

  public async Task DeletePaymentMethodAsync(Guid id)
  {
    var paymentMethod = await _repository.GetByIdAsync(id);

    if (paymentMethod == null)
    {
      throw new Exception("Método de pago no encontrado");
    }

    await _repository.DeleteAsync(id);
    await _repository.SaveChangesAsync();
  }

  public async Task<IEnumerable<PaymentMethod>> GetAllPaymentMethodsAsync()
  {
    return await _repository.GetAllAsync();
  }

  public async Task<PaymentMethod?> GetPaymentMethodByIdAsync(Guid id)
  {
    return await _repository.GetByIdAsync(id);
  }

  public async Task UpdatePaymentMethodAsync(Guid id, string name, string? description)
  {
    var paymentMethod = await _repository.GetByIdAsync(id);

    if (paymentMethod == null)
    {
      throw new Exception("Método de pago no encontrado");
    }

    paymentMethod.Update(name, description);
    await _repository.UpdateAsync(paymentMethod);
    await _repository.SaveChangesAsync();

  }
}