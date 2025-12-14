using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAttendanceAPI.Models
{
    public class Attendance
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [StringLength(100)]
        public string Name { get; set; } = "";

        [StringLength(7)]
        public string StuID { get; set; } = "";

        [StringLength(6)]
        public string LectureCode { get; set; } = "";

        [StringLength(10)]
        public string Group { get; set; } = "";

        public DateTime Time { get; set; } = DateTime.Now;

        public string LocationJson { get; set; } = "{\"Lat\":0,\"Lng\":0}";

        [NotMapped]
        public Location Location
        {
            get => System.Text.Json.JsonSerializer.Deserialize<Location>(LocationJson) ?? new();
            set => LocationJson = System.Text.Json.JsonSerializer.Serialize(value);
        }
    }
}