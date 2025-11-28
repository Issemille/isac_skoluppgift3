using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

public partial class PetsPage : ContentPage
{
	public PetsPage(PetsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
	
	protected override void OnAppearing()
	{
		base.OnAppearing();
		var viewModel = BindingContext as PetsViewModel;
		viewModel?.RefreshCommand.Execute(null);
	}
}
