using System.Collections.ObjectModel;
using System.Windows;
using SubControl.Commands;
using SubControl.Models;
using SubControl.Services;

namespace SubControl.ViewModels;

public class SubscriptionsViewModel : ViewModelBase
{
    private readonly SubscriptionsStore _store;
    private Subscription? _selectedSubscription;
    private Subscription _editableSubscription = CreateEmptySubscription();
    private string _formTitle = "Нова підписка";

    public SubscriptionsViewModel(SubscriptionsStore store)
    {
        _store = store;
        SaveCommand = new RelayCommand(_ => Save());
        NewCommand = new RelayCommand(_ => StartNew());
        EditCommand = new RelayCommand(_ => StartEdit(), _ => SelectedSubscription != null);
        DeleteCommand = new RelayCommand(_ => Delete(), _ => SelectedSubscription != null);
        ToggleStatusCommand = new RelayCommand(_ => ToggleStatus(), _ => SelectedSubscription != null);
    }

    public ObservableCollection<Subscription> Subscriptions => _store.Subscriptions;

    public IReadOnlyList<string> Categories => SubscriptionOptions.Categories;

    public IReadOnlyList<string> Currencies => SubscriptionOptions.Currencies;

    public IReadOnlyList<string> BillingPeriods => SubscriptionOptions.BillingPeriods;

    public IReadOnlyList<string> Statuses => SubscriptionOptions.Statuses;

    public Subscription? SelectedSubscription
    {
        get => _selectedSubscription;
        set
        {
            if (SetProperty(ref _selectedSubscription, value))
            {
                EditCommand.RaiseCanExecuteChanged();
                DeleteCommand.RaiseCanExecuteChanged();
                ToggleStatusCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public Subscription EditableSubscription
    {
        get => _editableSubscription;
        set => SetProperty(ref _editableSubscription, value);
    }

    public string FormTitle
    {
        get => _formTitle;
        set => SetProperty(ref _formTitle, value);
    }

    public RelayCommand SaveCommand { get; }

    public RelayCommand NewCommand { get; }

    public RelayCommand EditCommand { get; }

    public RelayCommand DeleteCommand { get; }

    public RelayCommand ToggleStatusCommand { get; }

    private void Save()
    {
        if (!ValidateForm())
        {
            return;
        }

        if (EditableSubscription.Id == 0)
        {
            _store.Add(EditableSubscription.Clone());
        }
        else
        {
            _store.Update(EditableSubscription.Clone());
        }

        StartNew();
    }

    private bool ValidateForm()
    {
        if (string.IsNullOrWhiteSpace(EditableSubscription.ServiceName))
        {
            MessageBox.Show("Вкажіть назву сервісу.", "SubControl", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        if (EditableSubscription.Price < 0)
        {
            MessageBox.Show("Вартість не може бути від'ємною.", "SubControl", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        return true;
    }

    private void StartNew()
    {
        EditableSubscription = CreateEmptySubscription();
        FormTitle = "Нова підписка";
        SelectedSubscription = null;
    }

    private void StartEdit()
    {
        if (SelectedSubscription == null)
        {
            return;
        }

        EditableSubscription = SelectedSubscription.Clone();
        FormTitle = "Редагування підписки";
    }

    private void Delete()
    {
        if (SelectedSubscription == null)
        {
            return;
        }

        var result = MessageBox.Show(
            $"Видалити підписку \"{SelectedSubscription.ServiceName}\"?",
            "SubControl",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        _store.Delete(SelectedSubscription);
        StartNew();
    }

    private void ToggleStatus()
    {
        if (SelectedSubscription == null)
        {
            return;
        }

        var updated = SelectedSubscription.Clone();
        updated.Status = updated.Status == SubscriptionOptions.ActiveStatus
            ? SubscriptionOptions.PausedStatus
            : SubscriptionOptions.ActiveStatus;
        _store.Update(updated);
    }

    private static Subscription CreateEmptySubscription()
    {
        return new Subscription
        {
            Category = SubscriptionOptions.DefaultCategory,
            Currency = SubscriptionOptions.DefaultCurrency,
            NextPaymentDate = DateTime.Today,
            BillingPeriod = SubscriptionOptions.DefaultPeriod,
            Status = SubscriptionOptions.ActiveStatus
        };
    }
}
