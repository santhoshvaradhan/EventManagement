using EventManagement.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.UnitTests.Builders
{
    public class CreateEventRequest
    {
        private  string _title = string.Empty;
        private  string? _description;
        private  string? _location;
        private  DateTime _startTime = DateTime.UtcNow;
        private  DateTime _endTime =  DateTime.UtcNow.AddHours(1);
        private  int _maxParticipants;

        public CreateEventRequest WithTitle(string title)
        {
            _title = title;
            return this;
        }
        public CreateEventRequest WithDescription(string description) 
        { 
            _description = description; 
            return this;
        }
        public CreateEventRequest WithLocation(string location)
        {
            _location = location;
            return this;
        }
        public CreateEventRequest WithStartTime(DateTime startTime)
        {
            _startTime = startTime;
            return this;
        }
        public CreateEventRequest WithEndTime(DateTime endTime)
        {
            _endTime = endTime;
            return this;
        }
        public CreateEventRequest WithMaxParticipants(int maxParticipants)
        {
            _maxParticipants = maxParticipants;
            return this;
        }

        public CreateEventDto Build()
        {
            return new CreateEventDto
            {
                Title = _title,
                Description = _description,
                Location = _location,
                StartTime = _startTime.ToUniversalTime(),
                EndTime = _endTime.ToUniversalTime(),
                MaxParticipants = _maxParticipants
            };
        }

    }
}
