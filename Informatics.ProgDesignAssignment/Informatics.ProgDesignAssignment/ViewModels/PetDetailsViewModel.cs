using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using System.Text.RegularExpressions;
using Informatics.ProgDesignAssignment.Validators;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class PetDetailsViewModel : BaseViewModel
{
    private readonly IPetService _petService;
    private readonly ISpeciesService _speciesService;

    public ObservableCollection<Species> Species { get; } = new();

    [ObservableProperty]
    private Pet pet;

    public PetDetailsViewModel(IPetService petService, ISpeciesService speciesService)
    {
        _petService = petService;
        _speciesService = speciesService;

        SavePetCommand = new AsyncRelayCommand(SavePetAsync);
        DeletePetCommand = new AsyncRelayCommand(DeletePetAsync);
    }

    public IAsyncRelayCommand SavePetCommand { get; }
    public IAsyncRelayCommand DeletePetCommand { get; }

    public async Task LoadPetAsync(int petId)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (petId == -1)
            {
                Pet = new Pet();
            }
            else
            {
                Pet = await _petService.GetPetByIdAsync(petId) ?? new Pet();
            }
            await LoadSpeciesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadSpeciesAsync()
    {
        try
        {
            var species = await _speciesService.GetSpeciesAsync();
            Species.Clear();
            foreach (var item in species)
            {
                Species.Add(item);
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private async Task SavePetAsync()
    {
        if (IsBusy) return;

        if (!PetValidator.ValidatePetData(Pet, out string errorMessage))
        {
            await Application.Current.MainPage.DisplayAlert("Error", errorMessage, "OK");
            return;
        }

        var existingPet = await _petService.GetPetByNoAsync(Pet.Number);
        if (existingPet != null && existingPet.Id != Pet.Id)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"The number '{Pet.Number}' is already taken.", "OK");
            return;
        }

        try
        {
            IsBusy = true;

            await _petService.SavePetAsync(Pet);

            await Application.Current.MainPage.DisplayAlert("Success", "The Pet was saved successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "An error occured saving the Pet.", "OK");
            Console.WriteLine($"Error saving pet: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }


    private async Task DeletePetAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            await _petService.DeletePetByIdAsync(Pet.Id);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}