using System;

namespace TmsApi.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public decimal? Grade { get; set; }

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public bool IsArchive { get; set; } = false;
    
     public string? IdempotencyKey { get; set; }
     
    public string Status { get; set; } = "Pending";

    public Student Student { get; set; } = null!;

    public Course Course { get; set; } = null!;
   
}