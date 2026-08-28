using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.DTOs;
using TmsApi.Domain.Entities;
using Microsoft.Extensions.Logging;
using TmsApi.Application.Interfaces;

namespace TmsApi.Infrastructure.Services;

public class EnrollmentService(
    TmsDbContext context,
    ILogger<EnrollmentService> logger) : IEnrollmentService
{
    public Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId,
        int id,
        CancellationToken ct)
    {
        return context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.Student.Name,
                e.Course.Title,
                e.Status,
                e.EnrolledAt
            ))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(
        int courseId,
        CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.Student.Name,
                e.Course.Title,
                e.Status,
                e.EnrolledAt
            ))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetAllAsync(
        CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.Student.Name,
                e.Course.Title,
                e.Status,
                e.EnrolledAt
            ))
            .ToListAsync(ct);
    }

    // Existing M6 functionality
    public async Task<EnrollmentResponseDto> CreateAsync(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow,
            Status = "Pending"
        };

        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);

        logger.LogInformation(
            "Student {StudentId} enrolled in course {CourseId}",
            request.StudentId,
            courseId);

        return (await GetByIdAsync(
            courseId,
            enrollment.Id,
            ct
        ))!;
    }

    // M7 functionality
    public async Task<EnrollmentResponseDto> AddAsync(
        int studentId,
        int courseId,
        CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = studentId,
            EnrolledAt = DateTime.UtcNow,
            Status = "Pending"
        };

        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);

        logger.LogInformation(
            "Student {StudentId} enrolled in course {CourseId}",
            studentId,
            courseId);

        return (await GetByIdAsync(
            courseId,
            enrollment.Id,
            ct
        ))!;
    }

    public async Task<EnrollmentResponseDto?> ApproveAsync(
        int id,
        CancellationToken ct)
    {
        var enrollment = await context.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (enrollment == null)
        {
            return null;
        }

        enrollment.Status = "Approved";

        await context.SaveChangesAsync(ct);

        return await context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.StudentId,
                e.Student.Name,
                e.Course.Title,
                e.Status,
                e.EnrolledAt
            ))
            .FirstAsync(ct);
    }


    public Task<bool> ExistsAsync(
        int courseId,
        int studentId,
        CancellationToken ct)
    {
        return context.Enrollments
            .AsNoTracking()
            .AnyAsync(
                e => e.CourseId == courseId &&
                     e.StudentId == studentId &&
                     !e.IsArchive,
                ct);
    }

    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetByStudentIdAsync(
    int studentId,
    CancellationToken ct)
{
    return await context.Enrollments
        .AsNoTracking()
        .Where(e => e.StudentId == studentId)
        .Select(e => new EnrollmentResponseDto(
            e.Id,
            e.CourseId,
            e.StudentId,
            e.Student.Name,
            e.Course.Title,
            e.Status,
            e.EnrolledAt
        ))
        .ToListAsync(ct);
}
}