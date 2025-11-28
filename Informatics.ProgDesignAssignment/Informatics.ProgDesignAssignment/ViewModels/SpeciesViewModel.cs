using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Informatics.ProgDesignAssignment.Models;
using Informatics.ProgDesignAssignment.Services;
using Informatics.ProgDesignAssignment.Pages;
using Informatics.ProgDesignAssignment.Interfaces;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class SpeciesViewModel : BaseViewModel
{
    private readonly ISpeciesService _speciesService;

    public ObservableCollection<Species> Species { get; } = new();

    public SpeciesViewModel(ISpeciesService speciesService)
    {
        _speciesService = speciesService;
        Title = "Species";

        RefreshCommand = new AsyncRelayCommand(LoadSpeciesAsync);
        OpenSpecieDetailsCommand = new RelayCommand<int>(OpenSpecieDetails);
        OpenAddSpecieCommand = new RelayCommand(OpenAddSpecie); 

    }

    public IAsyncRelayCommand RefreshCommand { get; }
    public IRelayCommand<int> OpenSpecieDetailsCommand { get; }
    public IRelayCommand OpenAddSpecieCommand { get; }


    private async Task LoadSpeciesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            var species = await _speciesService.GetSpeciesAsync();
            Species.Clear();
            foreach (var specie in species)
            {
                Species.Add(specie);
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

    private async void OpenAddSpecie()
    {
        await Shell.Current.GoToAsync(nameof(AddSpeciesPage));
    }

    private async void OpenSpecieDetails(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(SpeciesDetailsPage)}?speciesId={id}");
    }   

    
}
