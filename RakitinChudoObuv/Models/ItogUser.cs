using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogUser
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string Login { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public virtual ICollection<ItogOrder> ItogOrders { get; set; } = new List<ItogOrder>();

    public virtual ItogRole Role { get; set; } = null!;
}
