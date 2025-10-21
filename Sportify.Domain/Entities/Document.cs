using System;

namespace Sportify.Domain.Entities
{
    public sealed class Document
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string FileName { get; set; } = "";
        public string? FilePath { get; set; }
        public string? FileType { get; set; }
        public long? SizeBytes { get; set; }

        public DateTime UploadDateUtc { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
