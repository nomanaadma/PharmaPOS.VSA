using System.Reflection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Domain.BatchAggregate;
using PharmaPOS.Domain.BillingAggregate;
using PharmaPOS.Domain.CategoryAggregate;
using PharmaPOS.Domain.Common;
using PharmaPOS.Domain.CustomerAggregate;
using PharmaPOS.Domain.MediaAggregate;
using PharmaPOS.Domain.MedicineAggregate;
using PharmaPOS.Domain.PaymentMethodAggregate;
using PharmaPOS.Domain.PurchaseAggregate;
using PharmaPOS.Domain.SettingAggregate;
using PharmaPOS.Domain.SupplierAggregate;

using System.Text.Json;
using MediatR;

namespace PharmaPOS.Application.Persistence;

public class ApplicationDbContext(
	DbContextOptions<ApplicationDbContext> options,
	IPublisher publisher
	) : IdentityDbContext(options)
{
	public DbSet<Setting> Settings { get; set; } = null!;
	public DbSet<Media> Media { get; set; } = null!;
	public DbSet<Supplier> Suppliers { get; set; } = null!;
	public DbSet<Category> Categories { get; set; } = null!;
	public DbSet<PaymentMethod> PaymentMethods { get; set; } = null!;
	public DbSet<Customer> Customers { get; set; } = null!;
	public DbSet<Medicine> Medicines { get; set; } = null!;
	public DbSet<Purchase> Purchases { get; set; } = null!;
	public DbSet<Batch> Batches { get; set; } = null!;
	public DbSet<Bill> Bills { get; set; } = null!;
	public DbSet<BillItem> BillItems { get; set; } = null!;
	public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);
		builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	}

	public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
	{
		var domainEntities = ChangeTracker
			.Entries<AggregateRoot>()
			.Where(x => x.Entity.DomainEvents.Count != 0)
			.ToList();

		var domainEvents = domainEntities
			.SelectMany(x => x.Entity.DomainEvents)
			.ToList();

		domainEntities.ForEach(entity => entity.Entity.ClearDomainEvents());

		// Publish synchronous events directly before saving
		foreach (var domainEvent in domainEvents.Where(e => e is not IAsyncDomainEvent))
		{
			await publisher.Publish(domainEvent, ct);
		}
		
		// Serialize async events into OutboxMessages (saved in the same transaction)
		var asyncEvents = domainEvents
			.Where(e => e is IAsyncDomainEvent)
			.ToList();
		
		foreach (var asyncEvent in asyncEvents)
		{
			var outboxMessage = new OutboxMessage
			{
				Id = Guid.NewGuid(),
				Type = asyncEvent.GetType().AssemblyQualifiedName!,
				Content = JsonSerializer.Serialize(asyncEvent, asyncEvent.GetType()),
				OccurredOn = DateTime.UtcNow,
			};
			
			OutboxMessages.Add(outboxMessage);
		}
		
		// Save changes to the database (business data + outbox messages in one transaction)
		return await base.SaveChangesAsync(ct);
	}
}
