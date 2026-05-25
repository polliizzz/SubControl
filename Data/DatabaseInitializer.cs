using SubControl.Models;
using SubControl.Services;

namespace SubControl.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated();

        if (context.Subscriptions.Any())
        {
            return;
        }

        var today = DateTime.Today;

        // Початкові записи потрібні, щоб після першого запуску вікна не були порожніми.
        context.Subscriptions.AddRange(
            new Subscription
            {
                ServiceName = "Netflix",
                Category = "Стрімінг",
                Price = 249,
                Currency = SubscriptionOptions.DefaultCurrency,
                NextPaymentDate = today,
                BillingPeriod = SubscriptionOptions.DefaultPeriod,
                Status = SubscriptionOptions.ActiveStatus,
                Note = "Сімейний тариф"
            },
            new Subscription
            {
                ServiceName = "Spotify",
                Category = "Музика",
                Price = 149,
                Currency = SubscriptionOptions.DefaultCurrency,
                NextPaymentDate = today.AddDays(1),
                BillingPeriod = SubscriptionOptions.DefaultPeriod,
                Status = SubscriptionOptions.ActiveStatus,
                Note = "Студентський тариф"
            },
            new Subscription
            {
                ServiceName = "Adobe Creative Cloud",
                Category = "Софт",
                Price = 659,
                Currency = SubscriptionOptions.DefaultCurrency,
                NextPaymentDate = today.AddDays(3),
                BillingPeriod = SubscriptionOptions.DefaultPeriod,
                Status = SubscriptionOptions.ActiveStatus,
                Note = "Для навчальних проєктів"
            },
            new Subscription
            {
                ServiceName = "YouTube Premium",
                Category = "Стрімінг",
                Price = 99,
                Currency = SubscriptionOptions.DefaultCurrency,
                NextPaymentDate = today.AddDays(7),
                BillingPeriod = SubscriptionOptions.DefaultPeriod,
                Status = SubscriptionOptions.ActiveStatus,
                Note = "Особистий акаунт"
            },
            new Subscription
            {
                ServiceName = "Google One",
                Category = "Хмара",
                Price = 72,
                Currency = SubscriptionOptions.DefaultCurrency,
                NextPaymentDate = today.AddDays(10),
                BillingPeriod = SubscriptionOptions.DefaultPeriod,
                Status = SubscriptionOptions.ActiveStatus,
                Note = "Додаткове сховище"
            }
        );

        context.SaveChanges();
    }
}
