using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(TmsDbContext context) : ControllerBase
{
    // 1. Count active students with GPA >= 3.0
    [HttpGet("active-count")]
    public async Task<IActionResult> ActiveCount()
    {
        var count = await context.Students
            .Where(s => s.IsActive && s.GPA >= 3.0m)
            .CountAsync();

        return Ok(count);
    }

    // 2. Courses with the most enrollments
    [HttpGet("course-enrollments")]
    public async Task<IActionResult> CourseEnrollments()
    {
        var list = await context.Courses
            .Select(c => new
            {
                c.Title,
                EnrollmentCount = c.Enrollments.Count
            })
            .OrderByDescending(x => x.EnrollmentCount)
            .ToListAsync();

        return Ok(list);
    }

    // 3. Average GPA per course
    [HttpGet("average-gpa")]
    public async Task<IActionResult> AverageGpa()
    {
        var list = await context.Enrollments
            .GroupBy(e => e.Course.Title)
            .Select(g => new
            {
                Course = g.Key,
                AverageGPA = g.Average(e => e.Student.GPA)
            })
            .ToListAsync();

        return Ok(list);
    }

    // 4. Students with zero enrollments
    [HttpGet("never-enrolled")]
    public async Task<IActionResult> NeverEnrolled()
    {
        var list = await context.Students
            .Where(s => !s.Enrollments.Any())
            .Select(s => s.Name)
            .ToListAsync();

        return Ok(list);
    }
     


    [HttpGet("top-courses")]
    public async Task<IActionResult> StudentsOrder( int page=1, CancellationToken ct=default){
        const int pageSize=20;
        var students=await context.Students
               .OrderBy(s=>s.Name)
               .Skip((page-1)*pageSize)
               .Take(pageSize)
               .ToListAsync(ct);

               return Ok(students);
    }


    [HttpGet("Enrollments")]

    public async Task<IActionResult> EnrollmentOrder(){
       var enroll= await context.Enrollments.GroupBy(e=>e.Course.Title)
       .Select(g=> new {
        CourseTitle=g.Key,
        studentCount=g.Count()
       })
       .OrderByDescending(x=>x.studentCount)
       .Take(5)
       .ToListAsync();

       return Ok(enroll);
    } 
}