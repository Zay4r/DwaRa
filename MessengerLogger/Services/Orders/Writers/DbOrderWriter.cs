using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Services.Orders.Writers;

public class DbOrderWriter : IOrderWriter
{
    private readonly AppDbContext _db;

    public DbOrderWriter(AppDbContext db) => _db = db;

    public async Task SaveAsync(Order order, CancellationToken cancellationToken)
    {
        var alreadySaved = await _db.Orders.AnyAsync(existing =>
            existing.CustomerId == order.CustomerId
            && existing.SourceMessageId == order.SourceMessageId
            && existing.ConfirmationMessageId == order.ConfirmationMessageId
            && existing.ConfirmationType == order.ConfirmationType,
            cancellationToken);

        if (alreadySaved)
            return;

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
