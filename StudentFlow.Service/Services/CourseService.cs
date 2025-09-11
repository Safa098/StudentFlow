using AutoMapper;
using StudentFlow.Core.DTOs.CourseDtos;
using StudentFlow.Core.Entities;
using StudentFlow.Core.InterFaces.IRepositories;
using StudentFlow.Core.InterFaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Service.Services
{
    public class CourseService :ICourseService
    {
        private readonly IUnıtOfWork _unitOfWork;  // IUnıtOfWork (Türkçe ı)
        private readonly IMapper _mapper;

        public CourseService(IUnıtOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            var courses = await _unitOfWork.Repository<Course>().GetAllAsync();
            var courseDtos = new List<CourseDto>();

            foreach (var course in courses.Where(c => c.IsActive))
            {
                var teacher = await _unitOfWork.Repository<Teacher>().GetByIdAsync(course.TeacherId);
                var enrollmentCount = (await _unitOfWork.Repository<Enrollment>()
                    .FindAsync(e => e.CourseId == course.Id)).Count();

                var dto = _mapper.Map<CourseDto>(course);
                dto.EnrolledStudentCount = enrollmentCount;
                courseDtos.Add(dto);
            }

            return courseDtos;
        }

        public async Task<CourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(id);
            if (course == null || !course.IsActive) return null;

            var enrollmentCount = (await _unitOfWork.Repository<Enrollment>()
                .FindAsync(e => e.CourseId == course.Id)).Count();

            var dto = _mapper.Map<CourseDto>(course);
            dto.EnrolledStudentCount = enrollmentCount;

            return dto;
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            var course = _mapper.Map<Course>(createCourseDto);
            course.CreatedDate = DateTime.UtcNow;  // UtcNow kullanın
            course.IsActive = true;

            // DateTime'ları UTC'ye çevirin
            course.StartDate = createCourseDto.StartDate.ToUniversalTime();
            course.EndDate = createCourseDto.EndDate.ToUniversalTime();

            await _unitOfWork.Repository<Course>().AddAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return await GetCourseByIdAsync(course.Id);
        }

        public async Task<CourseDto> UpdateCourseAsync(UpdateCourseDto updateCourseDto)
        {
            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(updateCourseDto.Id);
            if (course == null) return null;

            course.CourseName = updateCourseDto.CourseName;
            course.Description = updateCourseDto.Description;
            course.Status = updateCourseDto.Status;
            course.StartDate = updateCourseDto.StartDate;
            course.EndDate = updateCourseDto.EndDate;
            course.Capacity = updateCourseDto.Capacity;
            course.UpdatedDate = DateTime.UtcNow;

            _unitOfWork.Repository<Course>().Update(course);
            await _unitOfWork.SaveChangesAsync();

            return await GetCourseByIdAsync(course.Id);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(id);
            if (course == null) return false;

            course.IsActive = false;
            course.UpdatedDate = DateTime.UtcNow;

            _unitOfWork.Repository<Course>().Update(course);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesByTeacherIdAsync(int teacherId)
        {
            var courses = await _unitOfWork.Repository<Course>()
                .FindAsync(c => c.TeacherId == teacherId && c.IsActive);

            var courseDtos = new List<CourseDto>();
            foreach (var course in courses)
            {
                var enrollmentCount = (await _unitOfWork.Repository<Enrollment>()
                    .FindAsync(e => e.CourseId == course.Id)).Count();

                var dto = _mapper.Map<CourseDto>(course);
                dto.EnrolledStudentCount = enrollmentCount;
                courseDtos.Add(dto);
            }

            return courseDtos;
        }

        public async Task<bool> EnrollStudentAsync(int courseId, int studentId)
        {
            // Ders var mı kontrol et
            var course = await _unitOfWork.Repository<Course>().GetByIdAsync(courseId);
            if (course == null || !course.IsActive) return false;

            // Öğrenci var mı kontrol et
            var student = await _unitOfWork.Repository<Student>().GetByIdAsync(studentId);
            if (student == null || !student.IsActive) return false;

            // Zaten kayıtlı mı kontrol et
            var existingEnrollment = await _unitOfWork.Repository<Enrollment>()
                .SingleOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == studentId);

            if (existingEnrollment != null) return false;

            // Kapasite kontrolü
            var currentEnrollments = await _unitOfWork.Repository<Enrollment>()
                .FindAsync(e => e.CourseId == courseId);

            if (currentEnrollments.Count() >= course.Capacity) return false;

            // Kayıt oluştur
            var enrollment = new Enrollment
            {
                CourseId = courseId,
                StudentId = studentId,
                EnrollmentDate = DateTime.UtcNow
            };

            await _unitOfWork.Repository<Enrollment>().AddAsync(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveStudentFromCourseAsync(int courseId, int studentId)
        {
            var enrollment = await _unitOfWork.Repository<Enrollment>()
                .SingleOrDefaultAsync(e => e.CourseId == courseId && e.StudentId == studentId);

            if (enrollment == null) return false;

            _unitOfWork.Repository<Enrollment>().Remove(enrollment);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
