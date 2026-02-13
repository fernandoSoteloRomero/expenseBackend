using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.PaymentMethods;

public interface IPaymentMethodService
{
  Task<Guid> CreatePaymentMethodAsync(string name, string? description);
  Task<IEnumerable<PaymentMethod>> GetAllPaymentMethodsAsync();
  Task<PaymentMethod?> GetPaymentMethodByIdAsync(Guid id);
  Task UpdatePaymentMethodAsync(Guid id, string name, string? description);
  Task DeletePaymentMethodAsync(Guid id);
}