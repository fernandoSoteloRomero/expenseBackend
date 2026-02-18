
using ExpenseTracker.Application.Expenses.Dtos;
using ExpenseTracker.Domain.Entities;
using Mapster;

namespace ExpenseTracker.Application.Mappers;

public class MappingConfig
{
  public static void RegisterMappings()
  {
    var config = TypeAdapterConfig.GlobalSettings;

    // * Configuraciones de mapeo para Expenses
    config.NewConfig<Expense, ExpenseResponse>()
      .Map(dest => dest.CategoryName, source => source.Category.Name)
      .Map(dest => dest.PaymentMethodName, source => source.PaymentMethod.Name)
      .Map(dest => dest.CurrencyCode, source => source.Currency.Code)
      .Map(dest => dest.CurrencySymbol, source => source.Currency.Symbol);
  }
}