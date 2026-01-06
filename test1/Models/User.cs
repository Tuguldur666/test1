using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace test1.Models;

public partial class User
{
    public int UserId { get; set; }

    public int DepId { get; set; }

    public int PosId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string UserName { get; set; } = null!;


    [Column("Passwords")]
    public byte[] PasswordHash { get; set; } = null!;

public bool? IsActive { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? LastLogin { get; set; }

    public virtual Department? Dep { get; set; } = null!;

    public virtual Position? Pos { get; set; } = null!;
}
