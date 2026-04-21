using EventManagement.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.UnitTests.Builders
{
    /// <summary>
    /// Builder Pattern => Creating Object for Test Cases
    /// </summary>
    public class EventBuilder
    {
        private Guid _id = Guid.NewGuid();
        private string _name = "Test Event";
        private DateTime _createdDate = DateTime.UtcNow;
        private DateTime _updatedDate = DateTime.UtcNow;
        private string _location = "Test Location";
        private int _maxParticipants = 0;
        private string _description = "Test Description";
        private bool _isActive = true;
        private DateTime _startTime = DateTime.UtcNow.AddDays(1);
        private DateTime _endTime = DateTime.UtcNow.AddDays(2);
        public EventBuilder WithId(Guid id)
        {
            _id = id;
            return this;
        }
        public EventBuilder WithName(string name)
        {
            _name = name;
            return this;
        }
        public EventBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }
        public EventBuilder WithCreateDate(DateTime createDate)
        {
            _createdDate = createDate.ToUniversalTime();
            return this;
        }
        public EventBuilder WithUpdateDate(DateTime updateDate)
        {
            _updatedDate = updateDate.ToUniversalTime();
            return this;
        }
        public EventBuilder WithLocation(string location)
        {
            _location = location;
            return this;
        }

        public EventBuilder WithMaxParticipants(int maxParticipants)
        {
            _maxParticipants = maxParticipants;
            return this;
        }
        public EventBuilder WithIsActive(bool isActive)
        {
            _isActive = isActive;
            return this;
        }

        public EventBuilder WithStartTime(DateTime startTime)
        {
            _startTime = startTime.ToUniversalTime();
            return this;
        }
        public EventBuilder WithEndTime(DateTime endTime)
        {
            _endTime = endTime.ToUniversalTime();
            return this;
        }
        public Event Build()
        {
            return new Event
            {
                Id = _id,
                Title = _name,
                Description = _description,
                IsActive = _isActive,
                Location = _location,
                MaxParticipants = _maxParticipants,
                CreateDate = _createdDate,
                StartTime = _startTime,
                EndTime = _endTime,
            };
        }
    }
}
