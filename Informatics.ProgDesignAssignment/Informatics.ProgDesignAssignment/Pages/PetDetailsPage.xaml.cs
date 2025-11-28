using Informatics.ProgDesignAssignment.ViewModels;

namespace Informatics.ProgDesignAssignment.Pages;

[QueryProperty(nameof(PetId), "petId")]	
public partial class PetDetailsPage : ContentPage
{

	private readonly PetDetailsViewModel _viewModel;

	private int _petId;
	public int PetId
	{
		get => _petId;
		set
		{
			_petId = value;
			LoadPetAsync(value);
		}
	}
	public PetDetailsPage(PetDetailsViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = _viewModel = viewModel;
	}

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

		if (_petId > 0)
		{
			await LoadPetAsync(_petId);
		}
    }

	private async Task LoadPetAsync(int petId)
	{
		if (_viewModel != null)
		{
			await _viewModel.LoadPetAsync(petId);
		}
	}
}
