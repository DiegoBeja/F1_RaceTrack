using System;
using System.Net.Http;
using F1App.Models;

namespace F1App.Services;

public class OpenF1Service
{
    private readonly HttpClient _http;

    public OpenF1Service()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.openf1.org/v1/")
        };
    }

    public async Task<List<DriverDTO>> GetDriversAsync(int sessionKey)
    {
        var driver = await _http.GetFromJsonAsync<List<DriverDTO>>($"drivers?&session_key={sessionKey}");
        return driver ?? new List<DriverDTO>();
    }
}
