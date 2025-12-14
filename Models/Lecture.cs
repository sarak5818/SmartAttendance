using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartAttendanceAPI.Models
{
    public class Lecture
    {
        [Key]
        [StringLength(6)]
        public string Code { get; set; } = "";

        [Required]
        [StringLength(200)]
        public string LectureName { get; set; } = "";

        [StringLength(100)]
        public string DoctorEmail { get; set; } = "";

        public string DurationJson { get; set; } = "{\"Hours\":0,\"Minutes\":0}";

        [NotMapped]
        public Duration Duration
        {
            get => System.Text.Json.JsonSerializer.Deserialize<Duration>(DurationJson) ?? new();
            set => DurationJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public string LocationJson { get; set; } = "{\"Lat\":0,\"Lng\":0}";

        [NotMapped]
        public Location Location
        {
            get => System.Text.Json.JsonSerializer.Deserialize<Location>(LocationJson) ?? new();
            set => LocationJson = System.Text.Json.JsonSerializer.Serialize(value);
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime EndTime { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
    }

    public class Location
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}