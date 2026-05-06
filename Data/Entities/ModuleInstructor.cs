namespace CollegeManagementSystem.Data.Entities
{
    public class ModuleInstructor
    {
        public int ModuleCode { get; set; }
        public Module Module { get; set; }

        public int InstructorCode { get; set; }
        public Instructor Instructor { get; set; }
    }
}
