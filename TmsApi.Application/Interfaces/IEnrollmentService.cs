using TmsApi.Application.DTOs;

namespace TmsApi.Application.Interfaces;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId,
        int id,
        CancellationToken ct);

    Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(
        int courseId,
        CancellationToken ct);

    Task<IReadOnlyList<EnrollmentResponseDto>> GetAllAsync(
        CancellationToken ct);

    Task<EnrollmentResponseDto> CreateAsync(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct);

    Task<EnrollmentResponseDto> AddAsync(
        int studentId,
        int courseId,
        CancellationToken ct);

    Task<EnrollmentResponseDto?> ApproveAsync(
        int id,
        CancellationToken ct);

    Task<bool> ExistsAsync(
        int courseId,
        int studentId,
        CancellationToken ct);
    Task<IReadOnlyList<EnrollmentResponseDto>> GetByStudentIdAsync(
    int studentId,
    CancellationToken ct);
}