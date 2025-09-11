using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.Entities
{
    public class Enrollment
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string? TeacherComment { get; set; }

       
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
