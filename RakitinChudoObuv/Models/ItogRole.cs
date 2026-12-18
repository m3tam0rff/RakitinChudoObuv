using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogRole
{
    public int RoleId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<ItogUser> ItogUsers { get; set; } = new List<ItogUser>();
}
