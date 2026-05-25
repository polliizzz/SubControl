using SubControl.Commands;
using SubControl.Services;

namespace SubControl.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly DashboardViewModel _dashboardViewModel;
    private readonly SubscriptionsViewModel _subscriptionsViewModel;
    private readonly PaymentsViewModel _paymentsViewModel;
    private readonly RemindersViewModel _remindersViewModel;
    private ViewModelBase _currentViewModel;
    private string _pageTitle = "Головна";

    public MainViewModel()
    {
        var store = new SubscriptionsStore(new SubscriptionService());
        var reminderService = new ReminderService();

        _dashboardViewModel = new DashboardViewModel(store, reminderService);
        _subscriptionsViewModel = new SubscriptionsViewModel(store);
        _paymentsViewModel = new PaymentsViewModel(store);
        _remindersViewModel = new RemindersViewModel(store, reminderService);
        _currentViewModel = _dashboardViewModel;

        ShowDashboardCommand = new RelayCommand(_ => Navigate(_dashboardViewModel, "Головна"));
        ShowSubscriptionsCommand = new RelayCommand(_ => Navigate(_subscriptionsViewModel, "Підписки"));
        ShowPaymentsCommand = new RelayCommand(_ => Navigate(_paymentsViewModel, "Платежі"));
        ShowRemindersCommand = new RelayCommand(_ => Navigate(_remindersViewModel, "Нагадування"));
    }

    public ViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public string PageTitle
    {
        get => _pageTitle;
        private set => SetProperty(ref _pageTitle, value);
    }

    public RelayCommand ShowDashboardCommand { get; }

    public RelayCommand ShowSubscriptionsCommand { get; }

    public RelayCommand ShowPaymentsCommand { get; }

    public RelayCommand ShowRemindersCommand { get; }

    private void Navigate(ViewModelBase viewModel, string title)
    {
        CurrentViewModel = viewModel;
        PageTitle = title;
    }
}
