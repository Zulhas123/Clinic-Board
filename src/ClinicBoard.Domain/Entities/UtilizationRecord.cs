using ClinicBoard.Domain.Common;

namespace ClinicBoard.Domain.Entities;

public sealed class UtilizationRecord : Entity
{
    public DateOnly Date { get; set; }
    public Guid OrganizationId { get; set; }
    public string EquipmentType { get; set; } = "CT";
    public int Count { get; set; }
}

