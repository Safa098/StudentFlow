namespace StudentsFlow.Web.Components.Models
{
    public class CourseModel
    {
        public int Id { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public string TeacherName { get; set; }
        public int Capacity { get; set; }
        public int EnrolledStudentCount { get; set; }
    }
}
