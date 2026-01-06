using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace test1.Models;

public partial class Position
{
    public int PosId { get; set; }

    public int DepId { get; set; }

    public string PositionName { get; set; } = null!;

    [Column("Descriptions")]
    public string? Description { get; set; }

    public virtual Department? Dep { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
