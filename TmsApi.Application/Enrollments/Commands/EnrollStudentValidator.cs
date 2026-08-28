using FluentValidation;

namespace TmsApi.Application.Enrollments.Commands;

public sealed class EnrollStudentValidator
    : AbstractValidator<EnrollStudentCommand>
{
    public EnrollStudentValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("StudentId must be greater than 0.");

        RuleFor(x => x.CourseCode)
            .NotEmpty()
            .WithMessage("CourseCode is required.")
            .Matches(@"^[A-Z]{3}-\d{3}$")
            .WithMessage("CourseCode must follow the format XXX-000, for example CSE-101.");
    }
}