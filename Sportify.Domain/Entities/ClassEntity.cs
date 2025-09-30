using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{

    public class ClassEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CoachId { get; set; }
        public Guid? TeacherId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public List<User> Students { get; set; } = new();

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }

}
