using System.Collections.ObjectModel;
using F1App.Models.Dtos;
using F1App.Services;
using F1App.Services.Interfaces;
using F1App.ViewModels;

namespace F1App.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IOpenF1Service _openF1Service;

    public HomeViewModel(IOpenF1Service openF1Service)
    {
        _openF1Service = openF1Service;
    }

    public ObservableCollection<StandingItem> DriversStandings { get; } = new();
    public ObservableCollection<StandingItem> TeamsStandings { get; } = new();

    private string _nexRaceName = "Loading...";
    public string NextRaceName
    {
        get => _nexRaceName;
        set { _nexRaceName = value; OnPropertyChanged(); }
    }

    private string _nextCircuit = string.Empty;
    public string NextCircuit
    {
        get => _nextCircuit;
        set { _nextCircuit = value; OnPropertyChanged(); }
    }

    private string _nextDate = "-";
    public string NextDate
    {
        get => _nextDate;
        set { _nextDate = value; OnPropertyChanged(); }
    }

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set
        {
            _errorMessage = value;
            OnPropertyChanged();
        }
    }

    private MeetingDTO? _nextRace;
    public MeetingDTO? NextRace
    {
        get => _nextRace;
        set
        {
            _nextRace = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var nextRace = await _openF1Service.GetNextRaceAsync(2027);
            if (nextRace != null)
            {
                NextRaceName = nextRace.MeetingName;
                NextCircuit = nextRace.CircuitShortName;
                NextDate = nextRace.DateStart.ToLocalTime().ToString("dd MMM - HH:mm");
            }
            else
            {
                NextRaceName = "Seasson finished";
                NextCircuit = "No upcoming races this year";
                NextDate = "-";
            }

            int raceSessionKey = 9839;
            var driversTask = _openF1Service.GetDriverStandingsAsync(raceSessionKey);
            var teamsTask = _openF1Service.GetTeamStandingsAsync(raceSessionKey);
            await Task.WhenAll(driversTask, teamsTask);

            DriversStandings.Clear();
            foreach (var item in driversTask.Result)
                DriversStandings.Add(item);

            TeamsStandings.Clear();
            foreach (var item in teamsTask.Result)
                TeamsStandings.Add(item);
        }
        catch (Exception)
        {
            ErrorMessage = "Couldn't load Fórmula 1 data.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}