using EventManagement.Entities;
using EventMangement.Repository.Contract;
using EventMangement.Repository.Data;
using Microsoft.EntityFrameworkCore;


namespace EventMangement.Repository.Concrete
{
    public class EventRepository : IEventRepository
    {
        private readonly EventDbContext _context;
        public EventRepository(EventDbContext context) 
        {
            _context = context;
        }

        public async Task AddAsync(IEvent @event, CancellationToken ct)
        {
            await _context.Events.AddAsync(@event as Event, ct);
            await _context.SaveChangesAsync();
        }
        public async Task<IEvent?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.Events.FindAsync(id, ct);
        }
        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        {
            _context.Events.Remove(await _context.Events.FindAsync(id, ct) ?? throw new Exception("event not found.."));
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(IEvent @event, CancellationToken ct)
        {
            _context.Events.Update(@event as Event);
            await _context.SaveChangesAsync(ct);
            return true;
        }
        public async Task<IEnumerable<IEvent>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Events.AsNoTracking().ToListAsync(ct);
        }
        public async Task<bool> ExistByTitleAsync(string title, CancellationToken ct)
        {
            return await _context.Events.AsNoTracking().AnyAsync(e=> e.Title==title, ct);
        }
    }
}
