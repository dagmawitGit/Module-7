using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/enrollments")]
[Produces("application/json")]
public class EnrollmentsListController(
    IEnrollmentService enrollmentService) : ControllerBase
{
    // GET: /api/enrollments
    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<EnrollmentResponseDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        CancellationToken ct)
    {
        var enrollments =
            await enrollmentService.GetAllAsync(ct);

        return Ok(enrollments);
    }

    // POST: /api/enrollments/{id}/approve
    [HttpPost("{id:int}/approve")]
    [ProducesResponseType(
        typeof(EnrollmentResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(
        int id,
        CancellationToken ct)
    {
        var result =
            await enrollmentService.ApproveAsync(id, ct);

        return Ok(result);
    }
}