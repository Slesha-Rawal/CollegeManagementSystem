using CollegeManagementSystem.Data;
using CollegeManagementSystem.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController(AppDBContext dbContext) : ControllerBase
    {
        //private AppDBContext _dbContext;
        //public CoursesController(AppDBContext dBContext) {
        //    this._dbContext = dBContext;
        //}

        [HttpPost]
        public IActionResult AddCourse(Course course)
        {
            dbContext.Courses.Add(course); 
            dbContext.SaveChanges();
            return Ok("Succesfully added");

        }

        [HttpGet]
        public IActionResult GetAllCourse()
        {
            var allCourses =  dbContext.Courses.ToList();
            return Ok(allCourses);
        }

        [HttpGet("GetCourseModule")]
        public IActionResult GetAllCourseWithModules()
        {
            var allCourses = dbContext.Courses.Select(
                c => new {c.CourseCode, c.Name, c.DurationYears, c.Modules}
                ).ToList();
            return Ok(allCourses);
        }
    }
}
