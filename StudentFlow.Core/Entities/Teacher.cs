using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Core.Entities
{
    public class Teacher:BaseEntity
    {
        public string UserId { get; set; }
        public string Department { get; set; }
        public string Title { get; set; } // Prof, Doç, Dr, Öğr.Gör vb.
        public DateTime HireDate { get; set; }

        public virtual ApplicationUser User { get; set; }
        public virtual ICollection<Course> Courses { get; set; }
    }
}
