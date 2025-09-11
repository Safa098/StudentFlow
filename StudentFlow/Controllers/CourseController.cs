using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentFlow.Core.DTOs.CourseDtos;
using StudentFlow.Core.InterFaces.IServices;
using System.Security.Claims;

namespace StudentFlow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ITeacherService _teacherService;

        public CourseController(ICourseService courseService, ITeacherService teacherService)
        {
            _courseService = courseService;
            _teacherService = teacherService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);

            if (course == null)
                return NotFound(new { message = "Course not found" });

            return Ok(course);
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<IActionResult> GetCoursesByTeacher(int teacherId)
        {
            var courses = await _courseService.GetCoursesByTeacherIdAsync(teacherId);
            return Ok(courses);
        }

        [HttpGet("my-courses")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var teacher = await _teacherService.GetTeacherByUserIdAsync(userId);

            if (teacher == null)
                return NotFound(new { message = "Teacher not found" });

            var courses = await _courseService.GetCoursesByTeacherIdAsync(teacher.Id);
            return Ok(courses);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto createCourseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _courseService.CreateCourseAsync(createCourseDto);

            if (course == null)
                return BadRequest(new { message = "Failed to create course" });

            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto updateCourseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != updateCourseDto.Id)
                return BadRequest(new { message = "ID mismatch" });

            // Öğretmen sadece kendi dersini güncelleyebilir
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            if (userRole == "Teacher")
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var teacher = await _teacherService.GetTeacherByUserIdAsync(userId);  // await (awai değil)
                var course = await _courseService.GetCourseByIdAsync(id);

                if (course.TeacherId != teacher.Id)
                    return Forbid("You can only update your own courses");
            }

            var updatedCourse = await _courseService.UpdateCourseAsync(updateCourseDto);

            if (updatedCourse == null)
                return NotFound(new { message = "Course not found" });

            return Ok(updatedCourse);  // return eklendi
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var result = await _courseService.DeleteCourseAsync(id);

            if (!result)
                return NotFound(new { message = "Course not found" });

            return Ok(new { message = "Course deleted successfully" });
        }

        [HttpPost("{courseId}/enroll/{studentId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> EnrollStudent(int courseId, int studentId)
        {
            var result = await _courseService.EnrollStudentAsync(courseId, studentId);

            if (!result)
                return BadRequest(new { message = "Enrollment failed. Student may already be enrolled or course is full." });

            return Ok(new { message = "Student enrolled successfully" });
        }

        [HttpDelete("{courseId}/enroll/{studentId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> RemoveStudent(int courseId, int studentId)
        {
            var result = await _courseService.RemoveStudentFromCourseAsync(courseId, studentId);

            if (!result)
                return NotFound(new { message = "Enrollment not found" });

            return Ok(new { message = "Student removed from course successfully" });
        }
    }
}