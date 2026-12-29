using System;
using System.Text.Json.Serialization;

namespace F1App.Models.Dtos;

public class DriverDTO
{
    [JsonPropertyName("driver_number")]
    public int DriverNumber { get; set; }

    [JsonPropertyName("full_name")]
    public string FullName { get; set; } = string.Empty;

    [JsonPropertyName("name_acronym")]
    public string NameAcronym { get; set; } = string.Empty;

    [JsonPropertyName("team_name")]
    public string TeamName { get; set; } = string.Empty;

    [JsonPropertyName("headshot_url")]
    public string? HeadShotUrl { get; set; } = string.Empty;
}

public class MeetingDTO
{
    [JsonPropertyName("meeting_key")]
    public int MeetingKey { get; set; }

    [JsonPropertyName("meeting_name")]
    public string MeetingName { get; set; } = string.Empty;

    [JsonPropertyName("meeting_official_name")]
    public string MeetingOfficialName { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;

    [JsonPropertyName("country_name")]
    public string CountryName { get; set; } = string.Empty;

    [JsonPropertyName("country_flag")]
    public string CountryFlag { get; set; } = string.Empty;

    [JsonPropertyName("circuit_short_name")]
    public string CircuitShortName { get; set; } = string.Empty;

    [JsonPropertyName("circuit_image")]
    public string CircuitImage { get; set; } = string.Empty;

    [JsonPropertyName("date_start")]
    public DateTime DateStart { get; set; }

    [JsonPropertyName("date_end")]
    public DateTime DateEnd { get; set; }

    [JsonPropertyName("is_cancelled")]
    public bool IsCancelled { get; set; }
}


public class DriverChampionshipDTO
{
    [JsonPropertyName("driver_number")]
    public int DriverNumber { set; get; }

    [JsonPropertyName("position_current")]
    public int PositionCurrent { set; get; }

    [JsonPropertyName("points_current")]
    public double PointsCurrent { get; set; }
}

public class TeamChampionshipDTO
{
    [JsonPropertyName("team_name")]
    public string TeamName { set; get; } = string.Empty;

    [JsonPropertyName("position_current")]
    public int PositionCurrent { set; get; }

    [JsonPropertyName("points_current")]
    public double PointsCurrent { set; get; }
}

public class StandingItem
{
    public string Position { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Points { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; } = string.Empty;
}