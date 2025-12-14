using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAttendanceAPI.Models
{
    public class SavedAttendance
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [StringLength(6)]
        public string LectureCode { get; set; } = "";

        [StringLength(200)]
        public string LectureName { get; set; } = "";

        public string RecordsJson { get; set; } = "[]";

        [NotMapped]
        public List<AttendanceRecord> Records
        {
            get => System.Text.Json.JsonSerializer.Deserialize<List<AttendanceRecord>>(RecordsJson) ?? new();
            set => RecordsJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public DateTime SavedAt { get; set; } = DateTime.Now;
    }

    public class AttendanceRecord
    {
        public string Name { get; set; } = "";
        public string StuID { get; set; } = "";
        public string LectureCode { get; set; } = "";
        public string Group { get; set; } = "";
        public DateTime Time { get; set; }
    }
}