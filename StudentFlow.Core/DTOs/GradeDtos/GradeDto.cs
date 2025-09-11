using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.DTOs.GradeDtos
{
    public class GradeDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string ExamType { get; set; }
        public decimal Score { get; set; }
        public decimal Weight { get; set; }
        public DateTime ExamDate { get; set; }
    }
}
