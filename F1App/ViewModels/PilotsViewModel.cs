using System.Collections.ObjectModel;
using F1App.Models.Dtos;
using F1App.Services.Interfaces;

namespace F1App.ViewModels;

public class PilotsViewModel : BaseViewModel
{
    private readonly IOpenF1Service _openF1Service;

    public PilotsViewModel(IOpenF1Service openF1Service)
    {
        _openF1Service = openF1Service;
    }

    public ObservableCollection<DriverDTO> Pilots { get; } = new();

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(); }
    }

    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public async Task LoadAsync(int sessionKey = 9839)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var drivers = await _openF1Service.GetDriversAsync(sessionKey);
            Pilots.Clear();
            foreach (var driver in drivers)
                Pilots.Add(driver);
        }
        catch (Exception)
        {
            ErrorMessage = "Couldn't load drivers";
        }
        finally
        {
            IsLoading = true;
        }
    }
}