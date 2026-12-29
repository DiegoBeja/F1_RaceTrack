using System.Collections.ObjectModel;
using F1App.Models.Dtos;
using F1App.Services.Interfaces;
using F1App.ViewModels;

namespace F1App.ViewModels;

public class ScheduleViewModel : BaseViewModel
{
    private readonly IOpenF1Service _openF1Service;

    public ScheduleViewModel(IOpenF1Service openF1Service)
    {
        _openF1Service = openF1Service;
    }

    public ObservableCollection<MeetingDTO> Schedule { get; } = new();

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

    public async Task LoadAsync(int year = 2027)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var meetings = await _openF1Service.GetScheduleAsync(year);
            Schedule.Clear();
            foreach (var meeting in meetings)
                Schedule.Add(meeting);
        }
        catch (Exception)
        {
            ErrorMessage = "Couldn't load the schedule";
        }
        finally
        {
            IsLoading = false;
        }
    }
}