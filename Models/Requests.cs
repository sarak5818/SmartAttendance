namespace SmartAttendanceAPI.Models
{
    public class StudentLoginRequest
    {
        public string Id { get; set; } = "";
        public string Pass { get; set; } = "";
    }

    public class DoctorLoginRequest
    {
        public string Email { get; set; } = "";
        public string Pass { get; set; } = "";
    }

    public class CheckLectureRequest
    {
        public string Code { get; set; } = "";
    }

    public class ChangePasswordRequest
    {
        public string NewPassword { get; set; } = "";
    }

    public class MarkAttendanceRequest
    {
        public string Name { get; set; } = "";
        public string StuID { get; set; } = "";
        public string LectureCode { get; set; } = "";
        public string Group { get; set; } = "";
        public Location Location { get; set; } = new();
    }

    public class StartLectureRequest
    {
        public string LectureName { get; set; } = "";
        public string DoctorEmail { get; set; } = "";
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}