using F1App.Models;
using F1App.Models.Dtos;
using F1App.Services.Interfaces;

namespace F1App.Tests.Fakes;

public class FakeOpenF1Service : IOpenF1Service
{
    public MeetingDTO? NextRaceToReturn { get; set; }
    public List<StandingItem> DriverStandingsToReturn { get; set; } = new();
    public List<StandingItem> TeamsStandingsToReturn { get; set; } = new();
    public List<MeetingDTO> SheduleToReturn { get; set; } = new();
    public List<TeamChampionshipDTO> TeamsToReturn { get; set; } = new();
    public bool ShouldThrowException { get; set; }

    public Task<List<DriverDTO>> GetDriversAsync(int sessionKey) => Task.FromResult(new List<DriverDTO>());
    public Task<MeetingDTO?> GetNextRaceAsync(int year)
    {
        if (ShouldThrowException)
            throw new HttpRequestException("Error simulado de red");

        return Task.FromResult(NextRaceToReturn);
    }

    public Task<List<StandingItem>> GetDriverStandingsAsync(int raceSessionKey)
    {
        if (ShouldThrowException)
            throw new HttpRequestException("Error simulado de red");

        return Task.FromResult(DriverStandingsToReturn);
    }

    public Task<List<StandingItem>> GetTeamStandingsAsync(int raceSessionKey)
    {
        if (ShouldThrowException)
            throw new HttpRequestException("Error simulado de red");

        return Task.FromResult(TeamsStandingsToReturn);
    }

    public Task<List<MeetingDTO>> GetScheduleAsync(int year)
    {
        if (ShouldThrowException)
            throw new HttpRequestException("Error simulado de red");

        return Task.FromResult(SheduleToReturn);
    }

    public Task<List<TeamChampionshipDTO>> GetTeamsAsync(int sessionKey)
    {
        if (ShouldThrowException)
            throw new HttpRequestException("Error simulado de red");

        return Task.FromResult(TeamsToReturn);
    }
}