using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.DTOs;

namespace TmsApi.Api.Controllers;
[ApiController]
[Route("api/test")]
public class TestController(TmsDbContext context) : ControllerBase
{
[HttpGet("deferred")]
public IActionResult TestDeferred()
{
Console.WriteLine("\n>>> STEP 1: Building the query object (nodatabase contact)...");
var query = context.Students.Where(s => s.GPA >= 3.0m);
Console.WriteLine(">>> STEP 2: Appending a sorting clause...");
var orderedQuery = query.OrderBy(s => s.Name);
Console.WriteLine(">>> STEP 3: Materializing query into a C# List...");
var results = orderedQuery.ToList(); // Execution is triggeredhere
Console.WriteLine(">>> STEP 4: Materialization finished. List populated.\n");
return Ok(results);
}


[HttpGet("translation-fail")]
public IActionResult TestTranslationFail()
{
Console.WriteLine("\n>>> STEP 1: Running non-translatable query...");
try{
var students = context.Students
.Where(s=>s.GPA>=3.5m)// EF Core does not know how to map this method to SQL
.ToList();
return Ok(students);
}
catch (Exception ex)
{
Console.WriteLine($">>> EXCEPTION CAUGHT: {ex.Message}\n");
return BadRequest(new { Message = ex.Message });
}

}

[HttpGet("report")]

public  async Task<IActionResult> GetReport(){
    var report=await context.Students
    .AsNoTracking()
        .Select(s=>new {
            s.Name,
            EnrollmentCount=s.Enrollments.Count

        }).ToListAsync();
        return Ok(report);
}


[HttpGet("student/{id}")]
public async Task<IActionResult> GetStudent(int id)
{
    var student = await context.Students
        .Where(s => s.Id == id)
        .Select(s => new UpdateStudentDto
        {
            Name = s.Name,
            GPA = s.GPA,
            LastUpdated = EF.Property<DateTime>(s, "LastUpdated")
        })
        .FirstOrDefaultAsync();

    if (student == null)
        return NotFound();

    return Ok(student);
}


[HttpPut("student/{id}")]
public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
{
    var student = await context.Students
        .FirstOrDefaultAsync(s => s.Id == id);

    if (student == null)
        return NotFound();

    var currentLastUpdated = context.Entry(student)
        .Property<DateTime>("LastUpdated")
        .CurrentValue;

    if (currentLastUpdated != dto.LastUpdated)
    {
        return Conflict("The student was already modified by another user.");
    }

    student.Name = dto.Name;
    student.GPA = dto.GPA;

    context.Entry(student)
        .Property<DateTime>("LastUpdated")
        .CurrentValue = DateTime.UtcNow;

    await context.SaveChangesAsync();

    return Ok(new
    {
        student.Id,
        student.Name,
        student.GPA,
        LastUpdated = context.Entry(student)
            .Property<DateTime>("LastUpdated")
            .CurrentValue
    });
}
[HttpPost("Archive")]

public async  Task<IActionResult> ActiveStudents(){
    var affectedRows= await context.Students.Where(s=>s.GPA<2.0m)
    .ExecuteUpdateAsync(setters=> setters.SetProperty(s=>s.IsActive,false));

    return Ok(new {
        Message="students archived successfully.",
        UpdatedRows= affectedRows
    });
}

[HttpGet("students")]
public async Task<IActionResult> GetStudents()
{
    var students = await context.Students.ToListAsync();
    return Ok(students);
}

}
