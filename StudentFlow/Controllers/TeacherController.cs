using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentFlow.Core.DTOs.TeacherDtos;
using StudentFlow.Core.InterFaces.IServices;
using System.Security.Claims;

namespace StudentFlow.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _teacherService;

        public TeacherController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> GetAllTeachers()
        {
            var teachers = await _teacherService.GetAllTeachersAsync();
            return Ok(teachers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Teacher,Student")]
        public async Task<IActionResult> GetTeacherById(int id)
        {
            var teacher = await _teacherService.GetTeacherByIdAsync(id);

            if (teacher == null)
                return NotFound(new { message = "Teacher not found" });

            return Ok(teacher);
        }

        [HttpGet("profile")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var teacher = await _teacherService.GetTeacherByUserIdAsync(userId);

            if (teacher == null)
                return NotFound(new { message = "Teacher profile not found" });

            return Ok(teacher);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeacher([FromBody] CreateTeacherDto createTeacherDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var teacher = await _teacherService.CreateTeacherAsync(createTeacherDto);

            if (teacher == null)
                return BadRequest(new { message = "Failed to create teacher" });

            return CreatedAtAction(nameof(GetTeacherById), new { id = teacher.Id }, teacher);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTeacher(int id, [FromBody] CreateTeacherDto updateTeacherDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var teacher = await _teacherService.UpdateTeacherAsync(id, updateTeacherDto);

            if (teacher == null)
                return NotFound(new { message = "Teacher not found" });

            return Ok(teacher);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            var result = await _teacherService.DeleteTeacherAsync(id);

            if (!result)
                return NotFound(new { message = "Teacher not found" });

            return Ok(new { message = "Teacher deleted successfully" });
        }
    }
}