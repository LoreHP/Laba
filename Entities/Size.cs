using System;
using System.Collections.Generic;

namespace obuv.Entities;

public partial class Size
{
    public int Id { get; set; }

    public string SizeValue { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
}
