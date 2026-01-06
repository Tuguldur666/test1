using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace test1.Models;

public partial class Department
{
    public int DepId { get; set; }

    public string DepName { get; set; } = null!;

    [Column("Descriptions")]
    public string? Description { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
