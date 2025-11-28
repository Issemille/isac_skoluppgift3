using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Interfaces;
using Informatics.ProgDesignAssignment.Models;
using Informatics.ProgDesignAssignment.Validators;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class SpeciesDetailsViewModel : BaseViewModel
{
    private readonly ISpeciesService _speciesService;
    private readonly IPetService _petService;

    public ObservableCollection<Pet> Pets { get; } = new();

    [ObservableProperty]
    private Species species;

    public SpeciesDetailsViewModel(ISpeciesService speciesService, IPetService petService)
    {
        _speciesService = speciesService;
        _petService = petService;

        SaveSpeciesCommand = new AsyncRelayCommand(SaveSpeciesAsync);
        DeleteSpeciesCommand = new AsyncRelayCommand(DeleteSpeciesAsync);
    }

    public IAsyncRelayCommand SaveSpeciesCommand { get; }
    public IAsyncRelayCommand DeleteSpeciesCommand { get; }

    public async Task LoadSpeciesAsync(int speciesId)
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;

            if (speciesId == -1)
            {
                Species = new Species();
            }
            else
            {
                Species = await _speciesService.GetSpeciesByIdAsync(speciesId) ?? new Species();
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

    private async Task SaveSpeciesAsync()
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
            await _speciesService.SaveSpeciesAsync(Species);
            await Application.Current.MainPage.DisplayAlert("Success", "The Species was saved successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "An error occured saving the Species.", "OK");
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }


    private async Task DeleteSpeciesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            await _speciesService.DeleteSpeciesByIdAsync(Species.Id);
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

