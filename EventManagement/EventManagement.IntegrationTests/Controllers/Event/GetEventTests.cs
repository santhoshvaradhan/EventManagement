using EventManagement.Entities;
using EventManagement.IntegrationTests.Seeders;
using EventManagment.IntegrationTests.Fixtures;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.IntegrationTests.Controllers.Event
{
    public class GetEventTests  : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _httpClient;
        public GetEventTests(CustomWebApplicationFactory factory)
        {
            _httpClient = factory.CreateClient();
        }

        [Fact]
        public async Task GetEvents_ReturnsSuccessStatusCode()
        {
            // Arrange 
            await new EventSeeder(_httpClient).SeedEventAsync();

            // Act
            var response = await _httpClient.GetAsync("/api/event");

            //Assert
            response.EnsureSuccessStatusCode();

            response.StatusCode.Should().BeEquivalentTo(StatusCodes.Status200OK);

            var events = await response.Content.ReadFromJsonAsync<List<Event>>();

            events?.Count().Should().Be(4);
            
        }
    }
}
