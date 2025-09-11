using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StudentFlow.Core.DTOs.TeacherDtos;
using StudentFlow.Core.Entities;
using StudentFlow.Core.Enums;
using StudentFlow.Core.InterFaces.IRepositories;
using StudentFlow.Core.InterFaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Service.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IUnıtOfWork _unitOfWork;  
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherService(IUnıtOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<TeacherDto>> GetAllTeachersAsync()
        {
            var teachers = await _unitOfWork.Repository<Teacher>().GetAllAsync();
            var teacherDtos = new List<TeacherDto>();

            foreach (var teacher in teachers)
            {
                var user = await _userManager.FindByIdAsync(teacher.UserId);
                var dto = _mapper.Map<TeacherDto>(teacher);
                dto.FirstName = user.FirstName;
                dto.LastName = user.LastName;
                dto.Email = user.Email;
                teacherDtos.Add(dto);
            }

            return teacherDtos;
        }

        public async Task<TeacherDto> GetTeacherByIdAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(id);
            if (teacher == null) return null;

            var user = await _userManager.FindByIdAsync(teacher.UserId);
            var dto = _mapper.Map<TeacherDto>(teacher);
            dto.FirstName = user.FirstName;
            dto.LastName = user.LastName;
            dto.Email = user.Email;

            return dto;
        }

        public async Task<TeacherDto> CreateTeacherAsync(CreateTeacherDto createTeacherDto)
        {
            // Kullanıcı oluştur
            var user = new ApplicationUser
            {
                Email = createTeacherDto.Email,
                UserName = createTeacherDto.Email,
                FirstName = createTeacherDto.FirstName,
                LastName = createTeacherDto.LastName,
                Role = UserRole.Teacher,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, createTeacherDto.Password);
            if (!result.Succeeded) return null;

            // Öğretmen kaydı oluştur
            var teacher = new Teacher
            {
                UserId = user.Id,
                Department = createTeacherDto.Department,
                Title = createTeacherDto.Title,
                HireDate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Teacher>().AddAsync(teacher);
            await _unitOfWork.SaveChangesAsync();

            return await GetTeacherByIdAsync(teacher.Id);
        }

        public async Task<TeacherDto> UpdateTeacherAsync(int id, CreateTeacherDto updateTeacherDto)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(id);
            if (teacher == null) return null;

            var user = await _userManager.FindByIdAsync(teacher.UserId);
            user.FirstName = updateTeacherDto.FirstName;
            user.LastName = updateTeacherDto.LastName;
            user.Email = updateTeacherDto.Email;
            await _userManager.UpdateAsync(user);

            teacher.Department = updateTeacherDto.Department;
            teacher.Title = updateTeacherDto.Title;

            _unitOfWork.Repository<Teacher>().Update(teacher);
            await _unitOfWork.SaveChangesAsync();

            return await GetTeacherByIdAsync(teacher.Id);
        }

        public async Task<bool> DeleteTeacherAsync(int id)
        {
            var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(id);
            if (teacher == null) return false;

            teacher.IsActive = false;
            _unitOfWork.Repository<Teacher>().Update(teacher);

            var user = await _userManager.FindByIdAsync(teacher.UserId);
            user.IsActive = false;
            await _userManager.UpdateAsync(user);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<TeacherDto> GetTeacherByUserIdAsync(string userId)
        {
            var teacher = await _unitOfWork.Repository<Teacher>()
                .SingleOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null) return null;

            return await GetTeacherByIdAsync(teacher.Id);
        }
    }
}
