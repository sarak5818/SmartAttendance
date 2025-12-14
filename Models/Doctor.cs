using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAttendanceAPI.Models
{
    public class Doctor
    {
        [Key]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        [Required]
        public string Pass { get; set; } = "";

        public string LecturesJson { get; set; } = "[]";

        [NotMapped] 
        public List<LectureRecord> Lectures
        {
            get => System.Text.Json.JsonSerializer.Deserialize<List<LectureRecord>>(LecturesJson) ?? new();
            set => LecturesJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public DateTime? LastLogin { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class LectureRecord
    {
        public string LectureName { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime Date { get; set; }
        public string Time { get; set; } = "";
    }
}