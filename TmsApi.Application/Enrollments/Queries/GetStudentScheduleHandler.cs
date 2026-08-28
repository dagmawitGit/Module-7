using MediatR;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Enrollments.Queries;

public sealed class GetStudentScheduleHandler
    : IRequestHandler<GetStudentScheduleQuery, ScheduleDto>
{
    private readonly IEnrollmentService _enrollmentService;

    public GetStudentScheduleHandler(
        IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<ScheduleDto> Handle(
        GetStudentScheduleQuery request,
        CancellationToken cancellationToken)
    {
        var enrollments = await _enrollmentService.GetByStudentIdAsync(
            request.StudentId,
            cancellationToken);

        var courses = enrollments
            .Select(e => new ScheduleItemDto(
                e.CourseName,
                "TBD"))
            .ToList();

        return new ScheduleDto(
            request.StudentId,
            courses);
    }
}