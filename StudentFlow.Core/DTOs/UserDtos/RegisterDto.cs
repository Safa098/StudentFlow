using StudentFlow.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.DTOs.UserDtos
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserRole Role { get; set; }
        public string? Department { get; set; }
        public string? StudentNumber { get; set; } // Öğrenci için
        public string? Title { get; set; } // Öğretmen için
    }
}
