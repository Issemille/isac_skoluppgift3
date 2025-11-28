using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Informatics.ProgDesignAssignment.ViewModels;

public partial class BaseViewModel : ObservableObject
{
 
    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string title;

    [ObservableProperty]
    private string errorMessage;

    [RelayCommand]
    public void ClearErrorMessage() => ErrorMessage = string.Empty;
}
