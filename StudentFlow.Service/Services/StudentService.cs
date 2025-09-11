using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StudentFlow.Core.DTOs.StudentDtos;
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
    public class StudentService : IStudentService
    {
        private readonly IUnıtOfWork _unitOfWork;  // IUnıtOfWork (Türkçe ı)
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentService(IUnıtOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _unitOfWork.Repository<Student>().GetAllAsync();
            var studentDtos = new List<StudentDto>();

            foreach (var student in students)
            {
                var user = await _userManager.FindByIdAsync(student.UserId);
                var dto = _mapper.Map<StudentDto>(student);
                dto.FirstName = user.FirstName;
                dto.LastName = user.LastName;
                dto.Email = user.Email;
                studentDtos.Add(dto);
            }

            return studentDtos;
        }

        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(id);
            if (student == null) return null;

            var user = await _userManager.FindByIdAsync(student.UserId);
            var dto = _mapper.Map<StudentDto>(student);
            dto.FirstName = user.FirstName;
            dto.LastName = user.LastName;
            dto.Email = user.Email;

            return dto;
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            // Kullanıcı oluştur
            var user = new ApplicationUser
            {
                Email = createStudentDto.Email,
                UserName = createStudentDto.Email,
                FirstName = createStudentDto.FirstName,
                LastName = createStudentDto.LastName,
                Role = UserRole.Student,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, createStudentDto.Password);
            if (!result.Succeeded) return null;

            // Öğrenci kaydı oluştur
            var student = new Student
            {
                UserId = user.Id,
                StudentNumber = createStudentDto.StudentNumber,
                Department = createStudentDto.Department,
                Grade = createStudentDto.Grade,
                EnrollmentDate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Student>().AddAsync(student);
            await _unitOfWork.SaveChangesAsync();

            return await GetStudentByIdAsync(student.Id);
        }

        public async Task<StudentDto> UpdateStudentAsync(UpdateStudentDto updateStudentDto)
        {
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(updateStudentDto.Id);
            if (student == null) return null;

            var user = await _userManager.FindByIdAsync(student.UserId);
            user.FirstName = updateStudentDto.FirstName;
            user.LastName = updateStudentDto.LastName;
            await _userManager.UpdateAsync(user);

            student.Department = updateStudentDto.Department;
            student.Grade = updateStudentDto.Grade;
            student.IsActive = updateStudentDto.IsActive;

            _unitOfWork.Repository<Student>().Update(student);
            await _unitOfWork.SaveChangesAsync();

            return await GetStudentByIdAsync(student.Id);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(id);
            if (student == null) return false;

            student.IsActive = false;
            _unitOfWork.Repository<Student>().Update(student);

            var user = await _userManager.FindByIdAsync(student.UserId);
            user.IsActive = false;
            await _userManager.UpdateAsync(user);

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<StudentDto> GetStudentByUserIdAsync(string userId)
        {
            var student = await _unitOfWork.Repository<Student>()
                .SingleOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return null;

            return await GetStudentByIdAsync(student.Id);
        }
    }
}
