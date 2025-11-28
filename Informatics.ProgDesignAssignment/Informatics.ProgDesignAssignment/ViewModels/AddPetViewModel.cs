using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Informatics.ProgDesignAssignment.Validators;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class AddPetViewModel : BaseViewModel
{
    private readonly IPetService _petService;
    private readonly ISpeciesService _speciesService;

    public ObservableCollection<Species> Species { get; } = new();

    [ObservableProperty]
    private Pet pet = new Pet
    {
        BirthDate = DateTime.Now
    };


    [ObservableProperty]
    private Species selectedSpecies;

    [ObservableProperty]
    private string errorMessage;

    public AddPetViewModel(IPetService petService, ISpeciesService speciesService)
    {
        _petService = petService;
        _speciesService = speciesService;

        SavePetCommand = new AsyncRelayCommand(SavePetAsync);
    }

    public IAsyncRelayCommand SavePetCommand { get; }


    public async Task LoadSpeciesAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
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
        finally
        {
            IsBusy = false;
        }
    }

    public async Task SavePetAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (Pet?.Species == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "You have to choose a Species for the Pet.", "OK");
                return;
            }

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

            await _petService.SavePetAsync(Pet);
            await Application.Current.MainPage.DisplayAlert("Success", "The Pet was saved succesfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (DbUpdateException)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Error saving the Pet.", "OK");
        }
        catch (Exception)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "An unknown error occured,", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }



}


