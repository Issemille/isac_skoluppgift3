using System.Reflection;
using Informatics.ProgDesignAssignment.Contexts;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Pages;
using Informatics.ProgDesignAssignment.Services;
using Informatics.ProgDesignAssignment.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Informatics.ProgDesignAssignment;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		var assembly = Assembly.GetExecutingAssembly();
		string appsettingsFileName = "Informatics.ProgDesignAssignment.appsettings.json";
		using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
		{
			if (stream != null)
			{
				builder.Configuration.AddJsonStream(stream);
			}
		}
		// Add database context to the service collection
		builder.Services.AddDbContext<VeterinaryClinicContext>(options =>
		{
			var connectionString =
	builder.Configuration.GetConnectionString("VeterinaryClinicDatabase");
			options.UseSqlServer(connectionString);
		});


		// Service klasser
		builder.Services.AddScoped<IPetService, PetService>();
		builder.Services.AddScoped<ISpeciesService, SpeciesService>();

		// ViewModels
		builder.Services.AddSingleton<PetsViewModel>();
		builder.Services.AddSingleton<SpeciesViewModel>();

		builder.Services.AddScoped<PetDetailsViewModel>();
		builder.Services.AddScoped<SpeciesDetailsViewModel>();
		builder.Services.AddScoped<AddPetViewModel>();
		builder.Services.AddScoped<AddSpeciesViewModel>();


		// Pages
		builder.Services.AddSingleton<PetsPage>();
		builder.Services.AddTransient<PetDetailsPage>();
		builder.Services.AddSingleton<SpeciesPage>();
		builder.Services.AddTransient<SpeciesDetailsPage>();
		builder.Services.AddTransient<AddPetPage>();
		builder.Services.AddTransient<AddSpeciesPage>();
		



#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
