using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Data;

public partial class NorthwindContext
{
    public virtual DbSet<EmployeeTerritory> EmployeeTerritories { get; set; }
}