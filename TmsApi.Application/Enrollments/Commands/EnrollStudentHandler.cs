using MediatR;
using TmsApi.Application.Common;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Commands;

public sealed class EnrollStudentHandler
    : IRequestHandler<
        EnrollStudentCommand,
        Result<EnrollmentCreated, EnrollmentError>>
{
    private readonly ICourseService _courseService;
    private readonly IEnrollmentService _enrollmentService;

    public EnrollStudentHandler(
        ICourseService courseService,
        IEnrollmentService enrollmentService)
    {
        _courseService = courseService;
        _enrollmentService = enrollmentService;
    }

    public async Task<Result<EnrollmentCreated, EnrollmentError>> Handle(
        EnrollStudentCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Find the course
        var course = await _courseService.GetByCodeAsync(
            request.CourseCode,
            cancellationToken);

        // 2. Course doesn't exist
        if (course is null)
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.CourseNotFound(request.CourseCode));
        }

        // 3. Check duplicate enrollment
        var alreadyEnrolled = await _enrollmentService.ExistsAsync(
            course.Id,
            request.StudentId,
            cancellationToken);

        if (alreadyEnrolled)
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.AlreadyEnrolled(
                    request.StudentId,
                    request.CourseCode));
        }

        // 4. Check course capacity
        if (course.EnrollmentCount >= course.MaxCapacity)
        {
            return Result<EnrollmentCreated, EnrollmentError>.Failure(
                EnrollmentError.CourseFull(
                    course.Title,
                    course.MaxCapacity));
        }

        // 5. Create enrollment
        var enrollment = await _enrollmentService.AddAsync(
            request.StudentId,
            course.Id,
            cancellationToken);

        // 6. Return success
        return Result<EnrollmentCreated, EnrollmentError>.Success(
            new EnrollmentCreated(
                enrollment.Id,
                request.StudentId,
                request.CourseCode));
    }
}