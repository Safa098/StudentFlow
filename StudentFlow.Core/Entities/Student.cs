using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.Entities
{
    public class Student : BaseEntity
    {
        public string StudentNumber { get; set; }
        public string UserId { get; set; }
        public string Department { get; set; }
        public int Grade { get; set; } // Sınıf (1,2,3,4)
        public DateTime EnrollmentDate { get; set; }

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set; }
        public virtual ICollection<StudentGrade> StudentGrade { get; set; } // Grade yerine StudentGrade
        public virtual ICollection<Attendance> Attendances { get; set; }




    }
}
