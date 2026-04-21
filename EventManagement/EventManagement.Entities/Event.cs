using System.ComponentModel.DataAnnotations;

namespace EventManagement.Entities
{
    public class Event : IEvent
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Location { get; set; }
        public int MaxParticipants { get; set; }
        public DateTime CreateDate {get;set;} = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
