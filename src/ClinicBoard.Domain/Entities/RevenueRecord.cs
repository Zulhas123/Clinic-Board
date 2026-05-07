using ClinicBoard.Domain.Common;

namespace ClinicBoard.Domain.Entities;

public sealed class RevenueRecord : Entity
{
    public DateOnly Date { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? ScreeningCourseId { get; set; }
    public Guid? OptionalTestId { get; set; }
    public decimal Amount { get; set; }
}

