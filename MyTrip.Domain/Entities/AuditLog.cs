using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrip.Domain.Entities
{
    public class AuditLog
    {
        public Guid Id { get; private set; }
        public string EventType { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private AuditLog() { }

        public AuditLog(string eventType, string description)
        {
            Id = Guid.NewGuid();
            EventType = eventType;
            Description = description;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
