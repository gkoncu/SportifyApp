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

        public Guid? CoachId { get; set; } // ApplicationUser.Id
        public Guid? TeacherId { get; set; }

        public ICollection<ApplicationUser>? Students { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
