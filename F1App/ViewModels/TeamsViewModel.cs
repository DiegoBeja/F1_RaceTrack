using System.Collections.ObjectModel;
using F1App.Models.Dtos;
using F1App.Services.Interfaces;

namespace F1App.ViewModels;

public class TeamsViewModel : BaseViewModel
{
    private readonly IOpenF1Service _openF1Service;

    public TeamsViewModel(IOpenF1Service openF1Service)
    {
        _openF1Service = openF1Service;
    }

    public ObservableCollection<TeamChampionshipDTO> Teams { get; } = new();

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

    public async Task LoadAsync(int raceSessionKey = 9839)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var teams = await _openF1Service.GetTeamsAsync(raceSessionKey);
            Teams.Clear();
            foreach (var team in teams)
                Teams.Add(team);
        }
        catch (Exception)
        {
            ErrorMessage = "Coulnd't load the teams";
        }
        finally
        {
            IsLoading = false;
        }
    }
}