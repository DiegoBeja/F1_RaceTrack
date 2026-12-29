using System;
using F1App.Models.Dtos;

namespace F1App.Services.Interfaces;

public interface IOpenF1Service
{
    Task<List<DriverDTO>> GetDriversAsync(int sessionKey);
    Task<MeetingDTO?> GetNextRaceAsync(int year);
    Task<List<StandingItem>> GetDriverStandingsAsync(int raceSessionKey);
    Task<List<StandingItem>> GetTeamStandingsAsync(int raceSessionKey);
    Task<List<MeetingDTO>> GetScheduleAsync(int year);
    Task<List<TeamChampionshipDTO>> GetTeamsAsync(int raceSessionKey);
}