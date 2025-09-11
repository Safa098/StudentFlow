using StudentFlow.Core.DTOs.CourseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.InterFaces.IServices
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllCoursesAsync();
        Task<CourseDto> GetCourseByIdAsync(int id);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto);
        Task<CourseDto> UpdateCourseAsync(UpdateCourseDto updateCourseDto);
        Task<bool> DeleteCourseAsync(int id);
        Task<IEnumerable<CourseDto>> GetCoursesByTeacherIdAsync(int teacherId);
        Task<bool> EnrollStudentAsync(int courseId, int studentId);
        Task<bool> RemoveStudentFromCourseAsync(int courseId, int studentId);
    }
}
