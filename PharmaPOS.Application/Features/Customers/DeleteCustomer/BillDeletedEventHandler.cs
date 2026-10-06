using MediatR;
using PharmaPOS.Domain.BillingAggregate.Events;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Domain.CustomerAggregate;

namespace PharmaPOS.Application.Features.Customers.DeleteCustomer;

public class BillDeletedEventHandler(
    ApplicationDbContext context) : INotificationHandler<BillDeletedEvent>
{
    public async Task Handle(BillDeletedEvent notification, CancellationToken ct)
    {
        
        var customer = await context.Customers.FindAsync([notification.CustomerId], ct);
        
        if (customer == null) return;
     
        if (customer.Gender != Gender.NotSpecified) return; 
        
        var hasBills = await context.Bills.HasBillsByCustomerAsync(notification.CustomerId, ct);
        
        if (hasBills) return; 
        
        context.Customers.Remove(customer);
        await context.SaveChangesAsync(ct);
        
    }
}


