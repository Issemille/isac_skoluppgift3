using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

public partial class SpeciesPage : ContentPage
{
	public SpeciesPage(SpeciesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	protected override async void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
		var viewModel = BindingContext as SpeciesViewModel;
		viewModel?.RefreshCommand.Execute(null);
	}
}