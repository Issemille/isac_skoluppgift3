using Informatics.ProgDesignAssignment.Models;
using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

[QueryProperty(nameof(Species), "selectedSpecies")]
public partial class AddPetPage : ContentPage
{

	private readonly AddPetViewModel _viewModel;

	private Species _selectedSpecies;
	public Species Species
	{
		get => _selectedSpecies;
		set
		{
			_selectedSpecies = value;
			LoadSpeciesAsync();
		}
	}

	public AddPetPage(AddPetViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
		await LoadSpeciesAsync();
	}


	private async Task LoadSpeciesAsync()
	{
		if (_viewModel != null)
		{
			await _viewModel.LoadSpeciesAsync();
		}
	}

	
}
    
    
