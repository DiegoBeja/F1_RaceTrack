using F1App.Models.Dtos;
using F1App.Tests.Fakes;
using F1App.ViewModels;
using Xunit;

namespace F1App.Tests.ViewModels;

public class HomeViewModelTest
{
    [Fact]
    public async Task LoadAsyn_WhenNextRaceExists_UpdateRaceInfoAndStandings()
    {
        var fakeService = new FakeOpenF1Service
        {
            NextRaceToReturn = new MeetingDTO
            {
                MeetingName = "Mexico City",
                CircuitShortName = "Hermanos Rodriguez",
                DateStart = new DateTime(2026, 10, 25, 20, 0, 0, DateTimeKind.Utc)
            },
            DriverStandingsToReturn = new List<StandingItem>
            {
                new() {Position = "1", Name = "Max Vestappen", Points="350"}
            },
            TeamsStandingsToReturn = new List<StandingItem>
            {
                new() {Position = "1", Name = "Mercedes", Points = "700"}
            }
        };

        var viewModel = new HomeViewModel(fakeService);
        await viewModel.LoadAsync();

        Assert.Equal("Mexico City", viewModel.NextRaceName);
        Assert.Equal("Hermanos Rodriguez", viewModel.NextCircuit);
        Assert.Single(viewModel.DriversStandings);
        Assert.Single(viewModel.TeamsStandings);
        Assert.False(viewModel.IsLoading);
        Assert.Null(viewModel.ErrorMessage);
    }

    [Fact]
    public async Task LoadAsyn_WhenNotUpcomingRace_ShowsSeassonFinished()
    {
        var fakeService = new FakeOpenF1Service
        {
            NextRaceToReturn = null
        };

        var viewModel = new HomeViewModel(fakeService);
        await viewModel.LoadAsync();

        Assert.Equal("Seasson finished", viewModel.NextRaceName);
        Assert.Equal("No upcoming races this year", viewModel.NextCircuit);
        Assert.Equal("-", viewModel.NextDate);
    }

    [Fact]
    public async Task LoadAsync_WhenServiceTrhows_SetsErrorMessage()
    {
        var fakeService = new FakeOpenF1Service
        {
            ShouldThrowException = true
        };

        var viewModel = new HomeViewModel(fakeService);
        await viewModel.LoadAsync();

        Assert.NotNull(viewModel.ErrorMessage);
        Assert.False(viewModel.IsLoading);
    }
}