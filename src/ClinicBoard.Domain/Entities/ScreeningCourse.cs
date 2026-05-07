using ClinicBoard.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace ClinicBoard.Domain.Entities;

public sealed class ScreeningCourse : Entity
{
    [Required]
    public required string Name { get; set; }
    public string? Code { get; set; }
}
