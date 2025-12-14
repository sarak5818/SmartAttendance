using System.ComponentModel.DataAnnotations;

namespace SmartAttendanceAPI.Models
{
    public class Student
    {
        [Key]
        [StringLength(7)]
        public string Id { get; set; } = "";

        [Required]
        public string Pass { get; set; } = "";

        [Required]
        [StringLength(10)]
        public string Group { get; set; } = "";

        [StringLength(100)]
        public string Name { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}