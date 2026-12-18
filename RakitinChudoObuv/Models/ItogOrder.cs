using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogOrder
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateOnly OrderDate { get; set; }

    public virtual ICollection<ItogOrderItem> ItogOrderItems { get; set; } = new List<ItogOrderItem>();

    public virtual ItogUser User { get; set; } = null!;
}
