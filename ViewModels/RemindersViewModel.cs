using System.Collections.ObjectModel;
using SubControl.Models;
using SubControl.Services;

namespace SubControl.ViewModels;

public class RemindersViewModel : ViewModelBase
{
    private readonly SubscriptionsStore _store;
    private readonly ReminderService _reminderService;

    public RemindersViewModel(SubscriptionsStore store, ReminderService reminderService)
    {
        _store = store;
        _reminderService = reminderService;
        _store.SubscriptionsChanged += (_, _) => Refresh();
        Refresh();
    }

    public ObservableCollection<ReminderItem> Reminders { get; } = new();

    private void Refresh()
    {
        Reminders.Clear();
        foreach (var reminder in _reminderService.BuildReminders(_store.Subscriptions))
        {
            Reminders.Add(reminder);
        }
    }
}
