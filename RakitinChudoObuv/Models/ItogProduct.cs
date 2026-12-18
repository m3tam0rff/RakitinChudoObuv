using System;
using System.Collections.Generic;

namespace RakitinChudoObuv.Models;

public partial class ItogProduct
{
    public int ProductId { get; set; }

    public string Category { get; set; } = null!;

    public string Subcategory { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Photo { get; set; }

    public string? Material { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<ItogOrderItem> ItogOrderItems { get; set; } = new List<ItogOrderItem>();

    public virtual ICollection<ItogStockItem> ItogStockItems { get; set; } = new List<ItogStockItem>();
}
