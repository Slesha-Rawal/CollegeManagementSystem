using Microsoft.AspNetCore.Mvc;
using CollegeManagementSystem.Models;

namespace CollegeManagementSystem.Controllers
{
    [ApiController]
    [Route("api/student")]
    public class StudentController : ControllerBase
    {
        // using a static list so that data stays across requests
        private static List<Student> students = new List<Student>
        {
            new Student { Id = "240036", Name = "Ram Sharma", Age = 21, Course = "BCA" },
            new Student { Id = "240037", Name = "Sita Thapa", Age = 22, Course = "BIT" }
        };

        // GET api/student/getall
        [HttpGet("getall")]
        public List<Student> GetAll()
        {
            return students;
        }

        // GET api/student/{id}
        [HttpGet("{id}")]
        public Student GetById(string id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            return student;
        }

        // POST api/student/add
        [HttpPost("add")]
        public string Add([FromBody] Student newStudent)
        {
            // check if student with same id already exists
            var existing = students.FirstOrDefault(s => s.Id == newStudent.Id);
            if (existing != null)
            {
                return "A student with this Id already exists.";
            }

            students.Add(newStudent);
            return "Student added successfully.";
        }

        // PUT api/student/update
        [HttpPut("update")]
        public string Update([FromBody] Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (student == null)
            {
                return "Student not found.";
            }

            // update the fields
            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Course = updatedStudent.Course;

            return "Student updated successfully.";
        }

        // DELETE api/student/delete/{id}
        [HttpDelete("delete/{id}")]
        public string Delete(string id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return "Student not found.";
            }

            students.Remove(student);
            return "Student deleted successfully.";
        }
    }
}
