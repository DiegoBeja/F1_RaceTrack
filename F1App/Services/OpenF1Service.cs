using System;
using System.Net.Http;
using F1App.Models.Dtos;
using System.Net.Http.Json;
using F1App.Services.Interfaces;

namespace F1App.Services;

public class OpenF1Service : IOpenF1Service
{
    private readonly HttpClient _http;

    public OpenF1Service(HttpClient httpClient)
    {
        _http = httpClient;
    }

    public async Task<List<DriverDTO>> GetDriversAsync(int sessionKey)
    {
        var driver = await _http.GetFromJsonAsync<List<DriverDTO>>($"drivers?session_key={sessionKey}");
        return driver ?? new List<DriverDTO>();
    }

    public async Task<MeetingDTO?> GetNextRaceAsync(int year)
    {
        var meetings = await _http.GetFromJsonAsync<List<MeetingDTO>>($"meetings?year={year}") ?? [];
        return meetings.Where(m => m.DateStart > DateTime.UtcNow).OrderBy(m => m.DateStart).FirstOrDefault();
    }

    public async Task<List<StandingItem>> GetDriverStandingsAsync(int raceSessionKey)
    {
        var standingTask = _http.GetFromJsonAsync<List<DriverChampionshipDTO>>($"championship_drivers?session_key={raceSessionKey}");
        var driverTask = GetDriversAsync(raceSessionKey);

        await Task.WhenAll(standingTask, driverTask);

        var standing = await standingTask ?? [];
        var driversByNumber = (await driverTask).ToDictionary(d => d.DriverNumber);

        return standing.OrderBy(s => s.PositionCurrent).Select(s =>
        {
            driversByNumber.TryGetValue(s.DriverNumber, out var driver);
            return new StandingItem
            {
                Position = s.PositionCurrent.ToString(),
                Name = driver?.FullName ?? $"Pilot #{s.DriverNumber}",
                Points = $"{s.PointsCurrent:0.#} PTS",
                PhotoUrl = driver?.HeadShotUrl ?? string.Empty
            };
        }).ToList();
    }

    public async Task<List<StandingItem>> GetTeamStandingsAsync(int raceSessionKey)
    {
        var standings = await _http.GetFromJsonAsync<List<TeamChampionshipDTO>>($"championship_teams?session_key={raceSessionKey}") ?? [];
        return standings.OrderBy(s => s.PositionCurrent).Select(s => new StandingItem
        {
            Position = s.PositionCurrent.ToString(),
            Name = s.TeamName,
            Points = $"{s.PointsCurrent:0.#} PTS"
        }).ToList();
    }

    public async Task<List<MeetingDTO>> GetScheduleAsync(int year)
    {
        var meetings = await _http.GetFromJsonAsync<List<MeetingDTO>>($"meetings?year={year}") ?? [];
        return meetings;
    }

    public async Task<List<TeamChampionshipDTO>> GetTeamsAsync(int raceSessionKey)
    {
        var teams = await _http.GetFromJsonAsync<List<TeamChampionshipDTO>>($"championship_teams?session_key={raceSessionKey}") ?? [];
        return teams;
    }
}
