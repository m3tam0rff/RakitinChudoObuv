using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogSize
{
    public decimal Size { get; set; }

    public virtual ICollection<ItogOrderItem> ItogOrderItems { get; set; } = new List<ItogOrderItem>();

    public virtual ICollection<ItogStockItem> ItogStockItems { get; set; } = new List<ItogStockItem>();
}
