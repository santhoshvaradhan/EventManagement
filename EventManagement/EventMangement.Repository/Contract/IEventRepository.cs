using EventManagement.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventMangement.Repository.Contract
{
    public interface IEventRepository
    {
        Task AddAsync(IEvent @event, CancellationToken ct);
        Task<IEvent?> GetByIdAsync(Guid id,CancellationToken ct);
        Task<bool> DeleteAsync(Guid id,CancellationToken ct);
        Task<bool> UpdateAsync(IEvent @event, CancellationToken ct);
        Task<IEnumerable<IEvent>> GetAllAsync(CancellationToken ct);
        Task<bool> ExistByTitleAsync(string title,CancellationToken ct);
    }
}
