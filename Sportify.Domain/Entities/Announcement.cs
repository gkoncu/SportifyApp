using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Announcement
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        public DateTime Date { get; set; }
        public int? ClassId { get; set; }
        public ClassEntity? Class { get; set; }
    }
}
