using System;

namespace CollegeManagementSystem.Data.Entities
{
    public class Enrollment
    {
        public int StudentCode { get; set; }
        public Student Student { get; set; }

        public int CourseCode { get; set; }
        public Course Course { get; set; }

        public DateTime EnrolledDate { get; set; }
    }
}
