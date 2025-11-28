using AuthenticationServices;
using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

[QueryProperty(nameof(SpeciesId), "speciesId")]
public partial class SpeciesDetailsPage : ContentPage
{

	private readonly SpeciesDetailsViewModel _viewModel;
	private int _speciesId;
	public int SpeciesId
	{
		get => _speciesId;
		set
		{
			_speciesId = value;
			LoadSpecieAsync(_speciesId);
		}
	}
	public SpeciesDetailsPage(SpeciesDetailsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

	protected override async void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
		if (_speciesId > 0)
		{
			await LoadSpecieAsync(_speciesId);
		}
	}

	private async Task LoadSpecieAsync(int specieId)
	{
		if (_viewModel != null)
		{
			await _viewModel.LoadSpeciesAsync(specieId);
		}
	}

	
	
}