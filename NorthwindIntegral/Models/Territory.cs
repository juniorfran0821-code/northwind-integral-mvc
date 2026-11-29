using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NorthwindIntegral.Models;

[Table("territories")]
[Index("RegionId", Name = "ix_territories_region_id")]
public partial class Territory
{
    [Key]
    [Column("territory_id")]
    [StringLength(20)]
    public string TerritoryId { get; set; } = null!;

    [Column("territory_description")]
    [StringLength(60)]
    public string TerritoryDescription { get; set; } = null!;

    [Column("region_id")]
    public short RegionId { get; set; }

    [ForeignKey("RegionId")]
    [InverseProperty("Territories")]
    public virtual Region Region { get; set; } = null!;

    [InverseProperty("Territory")]
    public virtual ICollection<EmployeeTerritory> EmployeeTerritories { get; set; } = new List<EmployeeTerritory>();
}