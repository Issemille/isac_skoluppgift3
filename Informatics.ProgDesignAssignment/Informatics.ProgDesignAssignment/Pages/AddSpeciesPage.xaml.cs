using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

public partial class AddSpeciesPage : ContentPage
{
	private readonly AddSpeciesViewModel _viewModel;
	public AddSpeciesPage(AddSpeciesViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
	}
}