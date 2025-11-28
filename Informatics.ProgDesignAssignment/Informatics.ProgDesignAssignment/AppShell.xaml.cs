using Informatics.ProgDesignAssignment.Pages;

namespace Informatics.ProgDesignAssignment;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		
		Routing.RegisterRoute(nameof(PetDetailsPage), typeof(PetDetailsPage));
		Routing.RegisterRoute(nameof(SpeciesDetailsPage), typeof(SpeciesDetailsPage));
		Routing.RegisterRoute(nameof(AddPetPage), typeof(AddPetPage));
		Routing.RegisterRoute(nameof(AddSpeciesPage), typeof(AddSpeciesPage));
		
	}
}