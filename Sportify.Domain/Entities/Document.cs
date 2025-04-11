using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Document
    {
        public int Id { get; set; }
        public int UserId { get; set; }  // FK -> User

        public string FileName { get; set; } = null!;
        public string FileType { get; set; } = null!;
        public DateTime UploadDate { get; set; }

        // Navigation
        public User? User { get; set; }
    }
}
