using System;
using ExpenseTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Persistence.Seed;

public class DbSeeder
{
  public static async Task SeedAsync(AppDbContext db, CancellationToken ct = default)
  {
    await db.Database.MigrateAsync(ct);


    if (!await db.Currencies.AsNoTracking().AnyAsync(ct))
    {
      db.Currencies.AddRange(
        new Currency("MXN", "Mexican Peso", "$"),
        new Currency("USD", "US Dollar", "$"),
        new Currency("EUR", "Euro", "€"),
        new Currency("GBP", "British Pound", "£"),
        new Currency("JPY", "Japanese Yen", "¥"),
        new Currency("AUD", "Australian Dollar", "A$"),
        new Currency("CAD", "Canadian Dollar", "C$"),
        new Currency("CHF", "Swiss Franc", "CHF"),
        new Currency("CNY", "Chinese Yuan", "¥"),
        new Currency("SEK", "Swedish Krona", "kr"),
        new Currency("NZD", "New Zealand Dollar", "NZ$"),
        new Currency("MXN", "Mexican Peso", "$"),
        new Currency("BRL", "Brazilian Real", "R$"),
        new Currency("INR", "Indian Rupee", "₹"),
        new Currency("RUB", "Russian Ruble", "₽"),
        new Currency("ZAR", "South African Rand", "R"),
        new Currency("TRY", "Turkish Lira", "₺"),
        new Currency("KRW", "South Korean Won", "₩"),
        new Currency("SGD", "Singapore Dollar", "S$"),
        new Currency("HKD", "Hong Kong Dollar", "HK$")
      );

      await db.SaveChangesAsync(ct);
    }
  }
}
