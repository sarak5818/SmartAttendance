using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LecturesController(AppDbContext context)
        {
            _context = context;
        }


        //جلب المحاضرة النشطة الحالية
        [HttpGet("active")]
        public async Task<ActionResult> GetActiveLecture()
        {
            var lecture = await _context.Lectures.FirstOrDefaultAsync(l => l.IsActive);
            if (lecture == null)
                return Ok(new { success = false, active = false, message = "No active lecture" });

            return Ok(new
            {
                success = true,
                active = true,
                lecture = lecture
            });
        }


        //جلب المحاضرة النشطة مع بيانات الدكتور
        [HttpGet("active/with-doctor")]
        public async Task<ActionResult> GetActiveLectureWithDoctor()
        {
            var lecture = await _context.Lectures
                .FirstOrDefaultAsync(l => l.IsActive);

            if (lecture == null)
                return Ok(new { success = false, active = false, message = "No active lecture" });

            var doctor = await _context.Doctors.FindAsync(lecture.DoctorEmail);

            return Ok(new
            {
                success = true,
                active = true,
                lecture = lecture,
                doctor = doctor != null ? new
                {
                    name = doctor.Name,
                    email = doctor.Email
                } : null
            });
        }


        //جلب المحاضرة الحالية
        [HttpGet("current")]
        public async Task<ActionResult> GetCurrentLecture()
        {
            var lecture = await _context.Lectures.FirstOrDefaultAsync(l => l.IsActive);
            if (lecture == null)
                return Ok(new
                {
                    success = true,
                    lecture = (object)null,
                    message = "No active lecture"
                });

            return Ok(new
            {
                success = true,
                lecture = lecture
            });
        }


        //بدء محاضرة جديدة + توليد كود
        [HttpPost("start")]
        public async Task<ActionResult> StartLecture([FromBody] StartLectureRequest request)
        {
            if (string.IsNullOrEmpty(request.LectureName))
                return Ok(new { success = false, message = "Lecture name is required" });

            var random = new Random();
            var code = random.Next(100000, 999999).ToString();

            var startTime = DateTime.Now;
            var endTime = startTime.AddHours(request.Hours).AddMinutes(request.Minutes);

            var lecture = new Lecture
            {
                Code = code,
                LectureName = request.LectureName,
                DoctorEmail = request.DoctorEmail,
                DurationJson = System.Text.Json.JsonSerializer.Serialize(new Duration
                {
                    Hours = request.Hours,
                    Minutes = request.Minutes
                }),
                LocationJson = System.Text.Json.JsonSerializer.Serialize(new Location
                {
                    Lat = request.Lat,
                    Lng = request.Lng
                }),
                CreatedAt = startTime,
                EndTime = endTime,
                IsActive = true
            };

            _context.Lectures.Add(lecture);
            await _context.SaveChangesAsync();

            var doctor = await _context.Doctors.FindAsync(request.DoctorEmail);
            if (doctor != null)
            {
                doctor.Lectures.Add(new LectureRecord
                {
                    LectureName = request.LectureName,
                    Code = code,
                    Date = startTime,
                    Time = startTime.ToString("HH:mm")
                });
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                success = true,
                message = "Lecture started successfully",
                code = code,
                lecture = new
                {
                    code = lecture.Code,
                    lectureName = lecture.LectureName,
                    duration = lecture.Duration,
                    location = lecture.Location,
                    createdAt = lecture.CreatedAt,
                    endTime = lecture.EndTime,
                    isActive = lecture.IsActive
                }
            });
        }


        //تعديل مدة المحاضرة
        [HttpPut("{code}/duration")]
        public async Task<ActionResult> UpdateDuration(string code, [FromBody] Duration duration)
        {
            var lecture = await _context.Lectures.FindAsync(code);
            if (lecture == null)
                return Ok(new { success = false, message = "Lecture not found" });

            lecture.DurationJson = System.Text.Json.JsonSerializer.Serialize(duration);
            lecture.EndTime = lecture.CreatedAt.AddHours(duration.Hours).AddMinutes(duration.Minutes);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Duration updated successfully"
            });
        }


        //جلب الوقت المتبقي للمحاضرة
        [HttpGet("{code}/remaining-time")]
        public async Task<ActionResult> GetRemainingTime(string code)
        {
            var lecture = await _context.Lectures.FindAsync(code);
            if (lecture == null)
                return Ok(new
                {
                    success = false,
                    message = "Lecture not found"
                });

            if (!lecture.IsActive)
                return Ok(new
                {
                    success = true,
                    active = false,
                    message = "Lecture is not active"
                });

            var remaining = lecture.EndTime - DateTime.Now;

            if (remaining.TotalSeconds <= 0)
            {
                lecture.IsActive = false;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    success = true,
                    active = false,
                    message = "Lecture has ended"
                });
            }

            return Ok(new
            {
                success = true,
                active = true,
                minutes = (int)remaining.TotalMinutes,
                seconds = remaining.Seconds,
                totalSeconds = (int)remaining.TotalSeconds,
                endTime = lecture.EndTime
            });
        }


        //إنهاء المحاضرة وحفظ الحضور
        [HttpPost("{code}/end")]
        public async Task<ActionResult> EndLecture(string code)
        {
            var lecture = await _context.Lectures.FindAsync(code);
            if (lecture == null)
                return Ok(new
                {
                    success = false,
                    message = "Lecture not found"
                });

            lecture.IsActive = false;

            var attendances = await _context.Attendances
                .Where(a => a.LectureCode == code)
                .ToListAsync();

            if (attendances.Any())
            {
                var savedAttendance = new SavedAttendance
                {
                    LectureCode = code,
                    LectureName = lecture.LectureName,
                    RecordsJson = System.Text.Json.JsonSerializer.Serialize(attendances.Select(a => new AttendanceRecord
                    {
                        Name = a.Name,
                        StuID = a.StuID,
                        LectureCode = a.LectureCode,
                        Group = a.Group,
                        Time = a.Time
                    }).ToList()),
                    SavedAt = DateTime.Now
                };

                _context.SavedAttendances.Add(savedAttendance);
                _context.Attendances.RemoveRange(attendances);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Lecture ended and attendance saved successfully",
                totalStudents = attendances.Count,
                lectureCode = code
            });
        }



        //جلب بيانات محاضرة معينة
        [HttpGet("{code}")]
        public async Task<ActionResult> GetLecture(string code)
        {
            var lecture = await _context.Lectures.FindAsync(code);
            if (lecture == null)
                return Ok(new
                {
                    success = false,
                    message = "Lecture not found"
                });

            return Ok(new
            {
                success = true,
                lecture = lecture
            });
        }
    }
}