using EventManagement.Entities;
using EventManagement.Services.Contract;
using EventManagement.Services.Dtos;
using EventMangement.Repository.Contract;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Services.Concrete
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;
        public EventService(IEventRepository eventRepository) 
        {
            _eventRepository = eventRepository;
        }

        public async Task<IEnumerable<IEvent>> GetAllEventAsync(CancellationToken ct)
        {
            return await _eventRepository.GetAllAsync(ct);
        }
        public async Task<bool> CreateEventAsync(CreateEventDto @event, CancellationToken ct)
        {
            try
            {
                if (string.IsNullOrEmpty(@event.Title) || string.IsNullOrWhiteSpace(@event.Title)) throw new ArgumentNullException("title is should not be null value");
                if (@event.EndTime <= @event.StartTime) throw new Exception("starting time of event should less than ending time of event");
                if (await _eventRepository.ExistByTitleAsync(@event.Title, ct)) throw new Exception("title is already exist in database, try another name.");
                var newEvent = new Event()
                {
                    Id = Guid.NewGuid(),
                    Title = @event.Title,
                    EndTime = @event.EndTime,
                    StartTime = @event.StartTime,
                    MaxParticipants = @event.MaxParticipants
                };
                await _eventRepository.AddAsync(newEvent, ct);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<IEvent?> GetEventByIdAsync(Guid id,CancellationToken ct)
        {
            try
            {
                return await _eventRepository.GetByIdAsync(id, ct) ?? throw new Exception("Event not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<bool> UpdateEventAsync(Guid id,IEvent @event,CancellationToken ct)
        {
            try
            {
                var existingEvent = await _eventRepository.GetByIdAsync(id, ct) ?? throw new Exception("event doesn't exist");
                if (string.IsNullOrEmpty(@event.Title) || string.IsNullOrWhiteSpace(@event.Title)) throw new ArgumentNullException("title is should not be null value");
                if (await _eventRepository.ExistByTitleAsync(@event.Title, ct)) throw new Exception("event title already exist");
                if ( @event.StartTime<=DateTime.UtcNow) throw new Exception("starting time of event should less than ending time of event");
                existingEvent.IsActive = @event.IsActive;
                existingEvent.StartTime = @event.StartTime;
                existingEvent.EndTime = @event.EndTime;
                existingEvent.Description = @event.Description;
                existingEvent.Title = @event.Title;
                existingEvent.Location = @event.Location;
                return await _eventRepository.UpdateAsync(existingEvent,ct) ? true : false;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public async Task<bool> DeleteEventAsync(Guid id, CancellationToken ct)
        {
            try
            {
                var existingEvent = await _eventRepository.GetByIdAsync(id, ct);
                if (existingEvent == null) throw new Exception("event doesn't exist") ;
                if (existingEvent.StartTime <= DateTime.UtcNow) throw new Exception("can't able to delete started event");
                existingEvent.IsActive = false;
                await _eventRepository.DeleteAsync(id, ct);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
                                                                                                                                                                                                                        