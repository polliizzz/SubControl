using System.ComponentModel.DataAnnotations;

namespace SubControl.Models;

public class Subscription
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ServiceName { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [MaxLength(10)]
    public string Currency { get; set; } = "грн";

    public DateTime NextPaymentDate { get; set; } = DateTime.Today;

    [MaxLength(40)]
    public string BillingPeriod { get; set; } = "Щомісячно";

    [MaxLength(30)]
    public string Status { get; set; } = "Активна";

    [MaxLength(300)]
    public string Note { get; set; } = string.Empty;

    // Для форми редагування зручно працювати з копією, щоб не міняти рядок таблиці до натискання "Зберегти".
    public Subscription Clone()
    {
        return new Subscription
        {
            Id = Id,
            ServiceName = ServiceName,
            Category = Category,
            Price = Price,
            Currency = Currency,
            NextPaymentDate = NextPaymentDate,
            BillingPeriod = BillingPeriod,
            Status = Status,
            Note = Note
        };
    }
}
