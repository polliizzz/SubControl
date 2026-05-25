namespace SubControl.Services;

public static class SubscriptionOptions
{
    // Списки для ComboBox винесені окремо, щоб не дублювати однаковий текст у ViewModel.
    public const string ActiveStatus = "Активна";
    public const string PausedStatus = "Призупинена";
    public const string CanceledStatus = "Скасована";
    public const string DefaultCurrency = "грн";
    public const string DefaultPeriod = "Щомісячно";
    public const string DefaultCategory = "Стрімінг";

    public static List<string> Categories { get; } = new()
    {
        "Стрімінг",
        "Музика",
        "Софт",
        "Хмара",
        "Навчання",
        "Інше"
    };

    public static List<string> Currencies { get; } = new()
    {
        DefaultCurrency,
        "USD",
        "EUR"
    };

    public static List<string> BillingPeriods { get; } = new()
    {
        DefaultPeriod,
        "Щоквартально",
        "Щорічно"
    };

    public static List<string> Statuses { get; } = new()
    {
        ActiveStatus,
        PausedStatus,
        CanceledStatus
    };
}
