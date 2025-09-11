using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.Entities
{
    public class Attendance:BaseEntity
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string? Note { get; set; }

      
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
    }
}
