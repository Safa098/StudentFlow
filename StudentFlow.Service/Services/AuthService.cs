using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentFlow.Core.DTOs.UserDtos;
using StudentFlow.Core.Entities;
using StudentFlow.Core.Enums;
using StudentFlow.Core.InterFaces.IRepositories;
using StudentFlow.Core.InterFaces.IServices;
using StudentFlow.Data.Repositories;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Service.Services
{
    public class AuthService:IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IUnıtOfWork _unitOfWork;  // IUnıtOfWork (Türkçe ı)

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration,
            IMapper mapper,
            IUnıtOfWork unitOfWork)  // IUnıtOfWork (Türkçe ı)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !user.IsActive)
                return null;

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded)
                return null;

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Token = GenerateJwtToken(user.Id, user.Email, user.Role.ToString());

            return userDto;
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = _mapper.Map<ApplicationUser>(registerDto);
            user.UserName = registerDto.Email;
            user.CreatedDate = DateTime.UtcNow;
            user.IsActive = true;

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
                return null;

            // Role göre Student veya Teacher kaydı oluştur
            if (registerDto.Role == UserRole.Student && !string.IsNullOrEmpty(registerDto.StudentNumber))
            {
                var student = new Student
                {
                    UserId = user.Id,
                    StudentNumber = registerDto.StudentNumber,
                    Department = registerDto.Department ?? "",
                    Grade = 1,
                    EnrollmentDate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<Student>().AddAsync(student);
            }
            else if (registerDto.Role == UserRole.Teacher && !string.IsNullOrEmpty(registerDto.Title))
            {
                var teacher = new Teacher
                {
                    UserId = user.Id,
                    Department = registerDto.Department ?? "",
                    Title = registerDto.Title,
                    HireDate = DateTime.UtcNow
                };
                await _unitOfWork.Repository<Teacher>().AddAsync(teacher);
            }

            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Token = GenerateJwtToken(user.Id, user.Email, user.Role.ToString());

            return userDto;
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }

        public string GenerateJwtToken(string userId, string email, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
