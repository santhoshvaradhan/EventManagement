using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using EventManagement.Entities;
using EventManagement.Services.Dtos;
using EventManagement.UnitTests.Builders;

namespace EventManagement.IntegrationTests.Seeders
{
    public class EventSeeder
    {
        private readonly HttpClient _httpClient;

        public EventSeeder(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task SeedEventAsync()
        {
            var Events = new List<CreateEventDto>
            {
                new CreateEventRequest().WithTitle("Hello").WithMaxParticipants(20).Build(),
                new CreateEventRequest().WithTitle("Welcome").WithMaxParticipants(30).WithDescription("").Build(),
                new CreateEventRequest().WithTitle("Title1").WithMaxParticipants(3).WithDescription("Welcome to Title1").Build(),
                new CreateEventRequest().WithTitle("Title2").WithMaxParticipants(23).WithDescription("Welcome to Title2").Build()
            };

            foreach (var EventRequest in Events)
            {
                var response = await _httpClient.PostAsJsonAsync("api/event", EventRequest);
            }
        }
    }
}
