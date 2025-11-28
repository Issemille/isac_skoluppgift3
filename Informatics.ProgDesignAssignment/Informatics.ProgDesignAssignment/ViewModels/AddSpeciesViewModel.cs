using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using Informatics.ProgDesignAssignment.Validators;
using Microsoft.EntityFrameworkCore;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class AddSpeciesViewModel : BaseViewModel
{
    private readonly IPetService _petService;
    private readonly ISpeciesService _speciesService;

    [ObservableProperty]
    private Species species = new Species();

    [ObservableProperty]
    private String errorMessage;

    public AddSpeciesViewModel(IPetService petService, ISpeciesService speciesService)
    {
        _petService = petService;
        _speciesService = speciesService;

        SaveSpeciesCommand = new AsyncRelayCommand(SaveSpeciesAsync);
    }

    public IAsyncRelayCommand SaveSpeciesCommand { get; }

    public async Task SaveSpeciesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (!SpeciesValidator.ValidateSpeciesData(Species, out string errorMessage))
            {
                await Application.Current.MainPage.DisplayAlert("Error", errorMessage, "OK");
                return;
            }

            var existingSpecies = await _speciesService.GetSpeciesByNameAsync(Species.Name);
            if (existingSpecies != null && existingSpecies.Id != Species.Id)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"The name '{Species.Name}' is already taken.", "OK");
                return;
            }
            await _speciesService.SaveSpeciesAsync(Species);
            await Application.Current.MainPage.DisplayAlert("Success", "The Species was saved successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (DbUpdateException)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "A database error occured.", "OK");
        }
        catch (Exception)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "An unknown error occured.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

}
