using AutoMapper;
using StudentFlow.Core.DTOs.CourseDtos;
using StudentFlow.Core.DTOs.GradeDtos;
using StudentFlow.Core.DTOs.StudentDtos;
using StudentFlow.Core.DTOs.TeacherDtos;
using StudentFlow.Core.DTOs.UserDtos;
using StudentFlow.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Service.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ApplicationUser, UserDto>();
            CreateMap<RegisterDto, ApplicationUser>();
            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();

            // Teacher Mappings
            CreateMap<Teacher, TeacherDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));
            CreateMap<CreateTeacherDto, Teacher>();

            // Course Mappings
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.TeacherName,
                    opt => opt.MapFrom(src => $"{src.Teacher.User.FirstName} {src.Teacher.User.LastName}"))
                .ForMember(dest => dest.EnrolledStudentCount,
                    opt => opt.MapFrom(src => src.Enrollments.Count));
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();

            // Grade Mappings
            CreateMap<StudentGrade, GradeDto>()
                .ForMember(dest => dest.StudentName,
                    opt => opt.MapFrom(src => $"{src.Student.User.FirstName} {src.Student.User.LastName}"))
                .ForMember(dest => dest.CourseName,
                    opt => opt.MapFrom(src => src.Course.CourseName));
            CreateMap<CreateGradeDto, StudentGrade>();

            // Attendance Mappings
            CreateMap<Attendance, AttendanceDto>()
                .ForMember(dest => dest.StudentName,
                    opt => opt.MapFrom(src => $"{src.Student.User.FirstName} {src.Student.User.LastName}"))
                .ForMember(dest => dest.CourseName,
                    opt => opt.MapFrom(src => src.Course.CourseName));
        }
    }
}
