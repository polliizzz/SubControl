using Microsoft.EntityFrameworkCore;
using SubControl.Data;
using SubControl.Models;

namespace SubControl.Services;

public class SubscriptionService
{
    public List<Subscription> GetAll()
    {
        using var context = new AppDbContext();
        return context.Subscriptions
            .AsNoTracking()
            .OrderBy(subscription => subscription.NextPaymentDate)
            .ToList();
    }

    public void Add(Subscription subscription)
    {
        using var context = new AppDbContext();
        context.Subscriptions.Add(subscription);
        context.SaveChanges();
    }

    public void Update(Subscription subscription)
    {
        using var context = new AppDbContext();
        context.Subscriptions.Update(subscription);
        context.SaveChanges();
    }

    public void Delete(int id)
    {
        using var context = new AppDbContext();
        var subscription = context.Subscriptions.Find(id);
        if (subscription == null)
        {
            return;
        }

        context.Subscriptions.Remove(subscription);
        context.SaveChanges();
    }
}
