using System.Reflection;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmaPOS.Application.BackgroundJobs;
using PharmaPOS.Application.Behaviors;
using PharmaPOS.Application.Interfaces;
using PharmaPOS.Application.Persistence;
using PharmaPOS.Application.Services;

namespace PharmaPOS.Application;

public static class ApplicationServiceCollectionExtensions
{
	
	public static IServiceCollection AddPersistence(this IServiceCollection services, string? connectionString)
	{
		if (string.IsNullOrEmpty(connectionString))
		{
			throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
		}

		services.AddDbContext<ApplicationDbContext>(options =>
		{
			options.UseNpgsql(connectionString, b => 
				b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
			options.EnableSensitiveDataLogging();
		});

		services.AddScoped<DbInitializer>();
		
		services.AddScoped<ICurrentUserProvider, CurrentUserProvider>();
		
		services.AddHostedService<OutboxMessageProcessor>();
		
		services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
			.AddRoles<IdentityRole>()
			.AddEntityFrameworkStores<ApplicationDbContext>()
			.AddDefaultTokenProviders();
		
		return services;
	}
	
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		var assembly = Assembly.GetExecutingAssembly(); 
		
		var scopedServices = assembly.GetTypes()
			.Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IApplicationService).IsAssignableFrom(t));

		foreach (var type in scopedServices)
		{
			services.AddScoped(type);
		}

		// Register MediatR handlers and Pipeline Behaviors
		services.AddMediatR(cfg => {
			cfg.RegisterServicesFromAssembly(assembly);
			cfg.AddOpenBehavior(typeof(AuthorizationBehavior<,>));
			cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
		});

		// Register FluentValidation validators
		services.AddValidatorsFromAssembly(assembly);
		
		var config = TypeAdapterConfig.GlobalSettings;
		config.Scan(assembly);
		
		return services;
	}
}