using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.Entities
{
    public class StudentGrade:BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string ExamType { get; set; } // Midterm, Final, Quiz, Project
        public decimal Score { get; set; }
        public decimal Weight { get; set; } // Ağırlık yüzdesi
        public DateTime ExamDate { get; set; }

        // Navigation properties
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
