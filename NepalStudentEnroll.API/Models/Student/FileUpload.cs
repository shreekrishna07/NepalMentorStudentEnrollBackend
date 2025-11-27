// Models/FileUpload.cs
using System.ComponentModel.DataAnnotations;

namespace NepalStudentEnroll.API.Models
{
    public class FileUpload
    {
        [Key]                       // YE LINE ADD KAR DE
        public long FileId { get; set; }
        public long StudentId { get; set; }

        public string FileType { get; set; } = null!;
        public string OriginalName { get; set; } = null!;
        public string StoredName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string Extension { get; set; } = null!;
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public Student Student { get; set; } = null!;
    }
}