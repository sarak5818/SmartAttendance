using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

//بتتحقق من ال ID وكلمة مرور الطالب
        [HttpPost("student/login")]
        public async Task<ActionResult> StudentLogin([FromBody] StudentLoginRequest request)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.Id && s.Pass == request.Pass);

            if (student == null)
            {
                return Unauthorized(new { success = false, message = "❌ Incorrect ID or Password" });
            }

            return Ok(new
            {
                success = true,
                message = "Login successful",
                role = "student",
                user = new { id = student.Id, name = student.Name, group = student.Group }
            });
        }


        //بتتحقق من Email وكلمة المرور
        [HttpPost("doctor/login")]
        public async Task<ActionResult> DoctorLogin([FromBody] DoctorLoginRequest request)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Email == request.Email && d.Pass == request.Pass);

            if (doctor == null)
            {
                return Unauthorized(new { success = false, message = "❌ Email or password incorrect" });
            }

            doctor.LastLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Login successful",
                role = "doctor",
                user = new { email = doctor.Email, name = doctor.Name, lectures = doctor.Lectures }
            });
        }



        //التحقق من وجود محاضرة نشطة بالكود المدخل
        [HttpPost("check-lecture")]
        public async Task<ActionResult> CheckActiveLecture([FromBody] CheckLectureRequest request)
        {
            var lecture = await _context.Lectures
                .FirstOrDefaultAsync(l => l.Code == request.Code && l.IsActive);

            if (lecture == null)
            {
                return Ok(new { exists = false, message = "لا توجد محاضرة نشطة بهذا الكود" });
            }

            if (DateTime.Now > lecture.EndTime)
            {
                lecture.IsActive = false;
                await _context.SaveChangesAsync();
                return Ok(new { exists = false, message = "المحاضرة انتهت" });
            }

            var remaining = lecture.EndTime - DateTime.Now;

            return Ok(new
            {
                exists = true,
                lecture = new
                {
                    code = lecture.Code,
                    name = lecture.LectureName,
                    duration = lecture.Duration,
                    endTime = lecture.EndTime,
                    remainingMinutes = (int)remaining.TotalMinutes
                }
            });
        }
    }
}