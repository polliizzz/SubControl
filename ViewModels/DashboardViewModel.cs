using System.Collections.ObjectModel;
using SubControl.Models;
using SubControl.Services;

namespace SubControl.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly SubscriptionsStore _store;
    private readonly ReminderService _reminderService;

    public DashboardViewModel(SubscriptionsStore store, ReminderService reminderService)
    {
        _store = store;
        _reminderService = reminderService;
        _store.SubscriptionsChanged += (_, _) => Refresh();
        Refresh();
    }

    public ObservableCollection<Subscription> UpcomingPayments { get; } = new();

    public ObservableCollection<Subscription> ActiveSubscriptions { get; } = new();

    public ObservableCollection<ReminderItem> Reminders { get; } = new();

    public int ActiveCount { get; private set; }

    public decimal CurrentMonthCost { get; private set; }

    public string NearestPaymentDate { get; private set; } = "-";

    public int UpcomingCount { get; private set; }

    public void Refresh()
    {
        var active = GetActiveSubscriptions();

        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        ActiveCount = active.Count;
        CurrentMonthCost = active
            .Where(subscription => subscription.NextPaymentDate.Date >= monthStart && subscription.NextPaymentDate.Date <= monthEnd)
            .Sum(subscription => subscription.Price);
        NearestPaymentDate = active.FirstOrDefault()?.NextPaymentDate.ToString("dd.MM.yyyy") ?? "-";
        UpcomingCount = active.Count(subscription => subscription.NextPaymentDate.Date <= today.AddDays(7));

        Fill(UpcomingPayments, active.Where(subscription => subscription.NextPaymentDate.Date <= today.AddDays(14)).Take(5));
        Fill(ActiveSubscriptions, active);
        Fill(Reminders, _reminderService.BuildReminders(active));

        OnPropertyChanged(nameof(ActiveCount));
        OnPropertyChanged(nameof(CurrentMonthCost));
        OnPropertyChanged(nameof(NearestPaymentDate));
        OnPropertyChanged(nameof(UpcomingCount));
    }

    private List<Subscription> GetActiveSubscriptions()
    {
        return _store.Subscriptions
            .Where(subscription => subscription.Status == SubscriptionOptions.ActiveStatus)
            .OrderBy(subscription => subscription.NextPaymentDate)
            .ToList();
    }

    private static void Fill<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }
}
