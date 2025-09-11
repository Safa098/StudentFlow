using StudentFlow.Core.DTOs.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.InterFaces.IServices
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto> GetStudentByIdAsync(int id);
        Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto);
        Task<StudentDto> UpdateStudentAsync(UpdateStudentDto updateStudentDto);
        Task<bool> DeleteStudentAsync(int id);
        Task<StudentDto> GetStudentByUserIdAsync(string userId);
    }
}
