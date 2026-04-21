using EventManagement.Entities;
using EventManagement.Services.Dtos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventManagement.Services.Contract
{
    public interface IEventService
    {
        Task<bool> CreateEventAsync(CreateEventDto @event,CancellationToken ct);
        Task<IEvent?> GetEventByIdAsync(Guid id,CancellationToken ct);
        Task<bool> UpdateEventAsync(Guid id, IEvent @event, CancellationToken ct);
        Task<IEnumerable<IEvent>> GetAllEventAsync(CancellationToken ct);
        Task<bool> DeleteEventAsync(Guid id,CancellationToken ct);
    }
}
