using SubControl.Models;

namespace SubControl.Services;

public class ReminderService
{
    private readonly int[] _reminderDays = { 0, 1, 3 };

    public List<ReminderItem> BuildReminders(IEnumerable<Subscription> subscriptions)
    {
        var today = DateTime.Today;
        var reminders = new List<ReminderItem>();

        foreach (var subscription in subscriptions)
        {
            if (subscription.Status != SubscriptionOptions.ActiveStatus)
            {
                continue;
            }

            var daysUntil = (subscription.NextPaymentDate.Date - today).Days;
            if (!_reminderDays.Contains(daysUntil))
            {
                continue;
            }

            reminders.Add(new ReminderItem
            {
                ServiceName = subscription.ServiceName,
                PaymentDate = subscription.NextPaymentDate,
                Amount = subscription.Price,
                Currency = subscription.Currency,
                DaysUntil = daysUntil
            });
        }

        return reminders
            .OrderBy(reminder => reminder.PaymentDate)
            .ToList();
    }
}
