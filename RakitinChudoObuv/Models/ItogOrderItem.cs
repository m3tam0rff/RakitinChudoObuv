using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogOrderItem
{
    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public decimal Size { get; set; }

    public int Amount { get; set; }

    public virtual ItogOrder Order { get; set; } = null!;

    public virtual ItogProduct Product { get; set; } = null!;

    public virtual ItogSize SizeNavigation { get; set; } = null!;
}
