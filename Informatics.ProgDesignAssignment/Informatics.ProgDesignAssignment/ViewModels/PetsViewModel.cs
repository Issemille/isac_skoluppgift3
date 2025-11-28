using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using Informatics.ProgDesignAssignment.Pages;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class PetsViewModel : BaseViewModel
{
    private readonly IPetService _petService;

    public ObservableCollection<Pet> Pets { get; } = new();

    public PetsViewModel(IPetService petService)
    {
        _petService = petService;
        Title = "Pets";

        RefreshCommand = new AsyncRelayCommand(LoadPetsAsync);
        OpenPetDetailsCommand = new RelayCommand<int>(OpenPetDetails);
        OpenAddPetCommand = new RelayCommand(OpenAddPet);
    }

    public IAsyncRelayCommand RefreshCommand { get; }  
    public IRelayCommand<int> OpenPetDetailsCommand { get; }
    public IRelayCommand OpenAddPetCommand { get; }

    private async Task LoadPetsAsync()
    {
        if (IsBusy) return; 

        try 
        {
            IsBusy = true;
            var pets = await _petService.GetPetsAsync();
            Pets.Clear();
            foreach (var pet in pets)
            {
                Pets.Add(pet);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }  

    private async void OpenAddPet() 
    {
        await Shell.Current.GoToAsync(nameof(AddPetPage));
    }

    private async void OpenPetDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(PetDetailsPage)}?petId={id}");
    }
}
