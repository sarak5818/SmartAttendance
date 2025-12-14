using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }


        //إحصائيات عامة للنظام
        [HttpGet("summary")]
        public async Task<ActionResult> GetSummary()
        {
            var totalStudents = await _context.Students.CountAsync();
            var totalDoctors = await _context.Doctors.CountAsync();
            var totalLectures = await _context.Lectures.CountAsync();
            var activeLectures = await _context.Lectures.CountAsync(l => l.IsActive);
            var totalAttendance = await _context.Attendances.CountAsync();
            var totalSavedAttendance = await _context.SavedAttendances.CountAsync();

            return Ok(new
            {
                totalStudents,
                totalDoctors,
                totalLectures,
                activeLectures,
                totalAttendance,
                totalSavedAttendance,
                generatedAt = DateTime.Now
            });
        }


        //تقرير المجموعات والطلاب
        [HttpGet("groups")]
        public async Task<ActionResult> GetGroupsReport()
        {
            var groups = await _context.Students
                .GroupBy(s => s.Group)
                .Select(g => new
                {
                    group = g.Key,
                    studentCount = g.Count(),
                    students = g.Select(s => new
                    {
                        id = s.Id,
                        name = s.Name
                    }).ToList()
                })
                .OrderBy(g => g.group)
                .ToListAsync();

            return Ok(groups);
        }


        //إحصائيات مفصلة للمجموعات
        [HttpGet("groups/stats")]
        public async Task<ActionResult> GetGroupsStatistics()
        {
            var groups = await _context.Students
                .GroupBy(s => s.Group)
                .Select(g => new
                {
                    Group = g.Key,
                    StudentCount = g.Count(),
                    Students = g.Select(s => new
                    {
                        Id = s.Id,
                        Name = s.Name
                    }).Take(10)
                })
                .OrderBy(g => g.Group)
                .ToListAsync();

            return Ok(groups);
        }


        //المواد الدراسية لكل مجموعة
        [HttpGet("group/{group}/materials")]
        public async Task<ActionResult> GetGroupMaterials(string group)
        {
            var studentsInGroup = await _context.Students
                .Where(s => s.Group == group)
                .Select(s => s.Id)
                .ToListAsync();

            var materials = await _context.SavedAttendances
                .Where(sa => sa.Records.Any(r => studentsInGroup.Contains(r.StuID)))
                .Select(sa => sa.LectureName)
                .Distinct()
                .ToListAsync();

            return Ok(new
            {
                Group = group,
                Materials = materials,
                StudentCount = studentsInGroup.Count
            });
        }


        //إحصائيات مادة معينة في مجموعة
        [HttpGet("material/{material}/group/{group}")]
        public async Task<ActionResult> GetMaterialGroupStats(string material, string group)
        {
            var students = await _context.Students
                .Where(s => s.Group == group)
                .ToListAsync();

            var result = new List<object>();

            foreach (var student in students)
            {
                var attendanceCount = await _context.SavedAttendances
                    .Where(sa => sa.LectureName == material)
                    .SelectMany(sa => sa.Records)
                    .CountAsync(r => r.StuID == student.Id);

                var lastAttendance = await _context.SavedAttendances
                    .Where(sa => sa.LectureName == material)
                    .SelectMany(sa => sa.Records)
                    .Where(r => r.StuID == student.Id)
                    .OrderByDescending(r => r.Time)
                    .Select(r => r.Time)
                    .FirstOrDefaultAsync();

                result.Add(new
                {
                    StudentName = student.Name,
                    StudentId = student.Id,
                    Material = material,
                    AttendanceCount = attendanceCount,
                    LastAttendance = lastAttendance,
                    Group = student.Group
                });
            }

            return Ok(result);
        }


        //تقرير حضور محاضرة معينة
        [HttpGet("attendance/lecture/{code}")]
        public async Task<ActionResult> GetLectureAttendance(string code)
        {
            var savedAttendance = await _context.SavedAttendances
                .FirstOrDefaultAsync(sa => sa.LectureCode == code);

            if (savedAttendance != null)
            {
                return Ok(new
                {
                    type = "saved",
                    lectureCode = savedAttendance.LectureCode,
                    lectureName = savedAttendance.LectureName,
                    savedAt = savedAttendance.SavedAt,
                    totalStudents = savedAttendance.Records.Count,
                    records = savedAttendance.Records
                });
            }

            var activeAttendance = await _context.Attendances
                .Where(a => a.LectureCode == code)
                .ToListAsync();

            var lecture = await _context.Lectures
                .FirstOrDefaultAsync(l => l.Code == code);

            if (activeAttendance.Any())
            {
                return Ok(new
                {
                    type = "active",
                    lectureCode = code,
                    lectureName = lecture?.LectureName ?? "Unknown",
                    totalStudents = activeAttendance.Count,
                    isActive = lecture?.IsActive ?? false,
                    records = activeAttendance.Select(a => new
                    {
                        name = a.Name,
                        stuID = a.StuID,
                        group = a.Group,
                        time = a.Time
                    }).ToList()
                });
            }

            return NotFound(new { message = "No attendance records found for this lecture" });
        }


        //سجل حضور طالب معين
        [HttpGet("student/{id}/attendance")]
        public async Task<ActionResult> GetStudentAttendance(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound(new { message = "Student not found" });
            }

            var savedAttendance = await _context.SavedAttendances
                .ToListAsync();

            var studentAttendance = new List<object>();

            foreach (var saved in savedAttendance)
            {
                var records = saved.Records.Where(r => r.StuID == id).ToList();
                if (records.Any())
                {
                    studentAttendance.Add(new
                    {
                        lectureCode = saved.LectureCode,
                        lectureName = saved.LectureName,
                        attendanceCount = records.Count,
                        attendanceDates = records.Select(r => r.Time).ToList()
                    });
                }
            }

            var activeAttendance = await _context.Attendances
                .Where(a => a.StuID == id)
                .ToListAsync();

            foreach (var att in activeAttendance)
            {
                var lecture = await _context.Lectures
                    .FirstOrDefaultAsync(l => l.Code == att.LectureCode);

                studentAttendance.Add(new
                {
                    lectureCode = att.LectureCode,
                    lectureName = lecture?.LectureName ?? "Active Lecture",
                    attendanceCount = 1,
                    attendanceDates = new List<DateTime> { att.Time },
                    isActive = true
                });
            }

            return Ok(new
            {
                student = new
                {
                    id = student.Id,
                    name = student.Name,
                    group = student.Group
                },
                totalLecturesAttended = studentAttendance.Count,
                attendanceDetails = studentAttendance
            });
        }



        //محاضرات دكتور معين
        [HttpGet("doctor/{email}/lectures")]
        public async Task<ActionResult> GetDoctorLectures(string email)
        {
            var doctor = await _context.Doctors.FindAsync(email);
            if (doctor == null)
            {
                return NotFound(new { message = "Doctor not found" });
            }

            var lectures = await _context.Lectures
                .Where(l => l.DoctorEmail == email)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();

            var lectureReports = new List<object>();

            foreach (var lecture in lectures)
            {
                var attendanceCount = await _context.Attendances
                    .CountAsync(a => a.LectureCode == lecture.Code);

                var savedAttendance = await _context.SavedAttendances
                    .FirstOrDefaultAsync(sa => sa.LectureCode == lecture.Code);

                lectureReports.Add(new
                {
                    code = lecture.Code,
                    name = lecture.LectureName,
                    createdAt = lecture.CreatedAt,
                    endTime = lecture.EndTime,
                    isActive = lecture.IsActive,
                    attendanceCount = savedAttendance?.Records.Count ?? attendanceCount,
                    duration = lecture.Duration
                });
            }

            return Ok(new
            {
                doctor = new
                {
                    email = doctor.Email,
                    name = doctor.Name,
                    totalLectures = lectures.Count
                },
                lectures = lectureReports
            });
        }
    }
}