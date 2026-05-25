namespace SubControl.Models;

public class ReminderItem
{
    public string ServiceName { get; set; } = string.Empty;

    public DateTime PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "грн";

    public int DaysUntil { get; set; }

    public string Message
    {
        get
        {
            return DaysUntil switch
            {
                0 => "Списання сьогодні",
                1 => "Платіж через 1 день",
                3 => "Платіж через 3 дні",
                _ => $"Платіж через {DaysUntil} дн."
            };
        }
    }
}
