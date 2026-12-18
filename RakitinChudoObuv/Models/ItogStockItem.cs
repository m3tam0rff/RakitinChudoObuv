using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogStockItem
{
    public int ProductId { get; set; }

    public decimal Size { get; set; }

    public int AvailableAmount { get; set; }

    public virtual ItogProduct Product { get; set; } = null!;

    public virtual ItogSize SizeNavigation { get; set; } = null!;
}
