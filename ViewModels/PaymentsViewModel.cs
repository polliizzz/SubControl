using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using SubControl.Commands;
using SubControl.Models;
using SubControl.Services;

namespace SubControl.ViewModels;

public class PaymentsViewModel : ViewModelBase
{
    private readonly SubscriptionsStore _store;
    private string _filterText = string.Empty;

    public PaymentsViewModel(SubscriptionsStore store)
    {
        _store = store;
        _store.SubscriptionsChanged += (_, _) => Refresh();
        PaymentsView = CollectionViewSource.GetDefaultView(Payments);
        PaymentsView.Filter = FilterPayment;
        PaymentsView.SortDescriptions.Add(new SortDescription(nameof(Subscription.NextPaymentDate), ListSortDirection.Ascending));
        Refresh();
        ClearFilterCommand = new RelayCommand(_ => FilterText = string.Empty);
    }

    public ObservableCollection<Subscription> Payments { get; } = new();

    public ICollectionView PaymentsView { get; }

    public RelayCommand ClearFilterCommand { get; }

    public string FilterText
    {
        get => _filterText;
        set
        {
            if (SetProperty(ref _filterText, value))
            {
                PaymentsView.Refresh();
            }
        }
    }

    private void Refresh()
    {
        Payments.Clear();
        foreach (var subscription in _store.Subscriptions
                     .Where(subscription => subscription.Status == SubscriptionOptions.ActiveStatus)
                     .OrderBy(subscription => subscription.NextPaymentDate))
        {
            Payments.Add(subscription);
        }

        PaymentsView.Refresh();
    }

    private bool FilterPayment(object item)
    {
        if (item is not Subscription subscription)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(FilterText))
        {
            return true;
        }

        return subscription.ServiceName.Contains(FilterText, StringComparison.CurrentCultureIgnoreCase)
               || subscription.Category.Contains(FilterText, StringComparison.CurrentCultureIgnoreCase)
               || subscription.Status.Contains(FilterText, StringComparison.CurrentCultureIgnoreCase);
    }
}
