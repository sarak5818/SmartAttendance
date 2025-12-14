using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAttendanceAPI.Data;
using SmartAttendanceAPI.Models;

namespace SmartAttendanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SystemController(AppDbContext context)
        {
            _context = context;
        }


        //فحص صحة النظام
        //عشان تعرف النظام شغال ولا لا
//عشان تتأكد الاتصال بالداتابيز مظبوط
//عشان تشوف احصائيات حية
        [HttpGet("health")]
        public async Task<ActionResult> HealthCheck()
        {
            try
            {
                var dbConnected = await _context.Database.CanConnectAsync();
                var studentCount = await _context.Students.CountAsync();
                var doctorCount = await _context.Doctors.CountAsync();
                var activeLectures = await _context.Lectures.CountAsync(l => l.IsActive);

                return Ok(new
                {
                    status = "healthy",
                    timestamp = DateTime.Now,
                    database = dbConnected ? "connected" : "disconnected",
                    statistics = new
                    {
                        students = studentCount,
                        doctors = doctorCount,
                        activeLectures = activeLectures
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = "unhealthy",
                    timestamp = DateTime.Now,
                    error = ex.Message
                });
            }
        }



        //مسح كل البيانات
        [HttpDelete("clear-all-data")]
        public async Task<ActionResult> ClearAllData()
        {
            try
            {
                _context.Students.RemoveRange(_context.Students);
                _context.Doctors.RemoveRange(_context.Doctors);
                _context.Lectures.RemoveRange(_context.Lectures);
                _context.Attendances.RemoveRange(_context.Attendances);
                _context.SavedAttendances.RemoveRange(_context.SavedAttendances);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    success = true,
                    message = "تم حذف كل البيانات بنجاح",
                    timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "خطأ في حذف البيانات",
                    error = ex.Message
                });
            }
        }



        //إعدادات النظام
        [HttpGet("config")]
        public ActionResult GetConfig()
        {
            var config = new
            {
                systemName = "Smart Attendance System",
                version = "1.0.0",
                university = "Assiut University of Technology",
                features = new[]
                {
                    "Student Registration",
                    "Doctor Registration",
                    "Lecture Management",
                    "Attendance Tracking",
                    "Reports & Statistics"
                },
                apiEndpoints = 8,
                database = "SQL Server",
                supportedBrowsers = new[] { "Chrome", "Firefox", "Edge" }
            };

            return Ok(config);
        }


        //معلومات الداتابيز
        [HttpGet("database-info")]
        public async Task<ActionResult> GetDatabaseInfo()
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                var database = connection.Database;
                var server = connection.DataSource;

                var studentCount = await _context.Students.CountAsync();
                var doctorCount = await _context.Doctors.CountAsync();
                var lectureCount = await _context.Lectures.CountAsync();
                var attendanceCount = await _context.Attendances.CountAsync();
                var savedAttendanceCount = await _context.SavedAttendances.CountAsync();

                return Ok(new
                {
                    server,
                    database,
                    connectionString = connection.ConnectionString?.Split(';')[0],
                    tables = new[]
                    {
                        new { name = "Students", count = studentCount },
                        new { name = "Doctors", count = doctorCount },
                        new { name = "Lectures", count = lectureCount },
                        new { name = "Attendances", count = attendanceCount },
                        new { name = "SavedAttendances", count = savedAttendanceCount }
                    },
                    totalRecords = studentCount + doctorCount + lectureCount + attendanceCount + savedAttendanceCount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "خطأ في جلب معلومات الداتابيز",
                    error = ex.Message
                });
            }
        }
    }
}