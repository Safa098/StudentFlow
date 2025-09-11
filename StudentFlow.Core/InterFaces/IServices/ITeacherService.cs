using StudentFlow.Core.DTOs.TeacherDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.InterFaces.IServices
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherDto>> GetAllTeachersAsync();
        Task<TeacherDto> GetTeacherByIdAsync(int id);
        Task<TeacherDto> CreateTeacherAsync(CreateTeacherDto createTeacherDto);
        Task<TeacherDto> UpdateTeacherAsync(int id, CreateTeacherDto updateTeacherDto);
        Task<bool> DeleteTeacherAsync(int id);
        Task<TeacherDto> GetTeacherByUserIdAsync(string userId);
    }
}
