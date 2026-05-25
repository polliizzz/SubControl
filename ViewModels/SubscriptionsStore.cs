using System.Collections.ObjectModel;
using SubControl.Models;
using SubControl.Services;

namespace SubControl.ViewModels;

public class SubscriptionsStore
{
    private readonly SubscriptionService _subscriptionService;

    public SubscriptionsStore(SubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
        Load();
    }

    public ObservableCollection<Subscription> Subscriptions { get; } = new();

    public event EventHandler? SubscriptionsChanged;

    // Після кожної операції перечитуємо дані з БД, щоб усі сторінки бачили однаковий список.
    public void Load()
    {
        Subscriptions.Clear();
        foreach (var subscription in _subscriptionService.GetAll())
        {
            Subscriptions.Add(subscription);
        }

        SubscriptionsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Add(Subscription subscription)
    {
        _subscriptionService.Add(subscription);
        Load();
    }

    public void Update(Subscription subscription)
    {
        _subscriptionService.Update(subscription);
        Load();
    }

    public void Delete(Subscription subscription)
    {
        _subscriptionService.Delete(subscription.Id);
        Load();
    }
}
