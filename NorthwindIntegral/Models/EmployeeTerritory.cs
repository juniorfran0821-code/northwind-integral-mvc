using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindIntegral.Models;

[PrimaryKey("EmployeeId", "TerritoryId")]
[Table("employee_territories")]
[Index("TerritoryId", Name = "ix_employee_territories_territory_id")]
public partial class EmployeeTerritory
{
    [Column("employee_id")]
    public short EmployeeId { get; set; }

    [Column("territory_id")]
    [StringLength(20)]
    public string TerritoryId { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("EmployeeTerritories")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("TerritoryId")]
    [InverseProperty("EmployeeTerritories")]
    public virtual Territory Territory { get; set; } = null!;
}