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
            public int UserId { get; set; }

            public string FileName { get; set; } = string.Empty;
            public string FilePath { get; set; } = string.Empty;
            public string FileType { get; set; } = string.Empty;
            public DateTime UploadDate { get; set; } = DateTime.UtcNow;


            public User User { get; set; } = null!;
        }

}
