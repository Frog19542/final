using System;
using System.Collections.Generic;

namespace final;

public partial class Order
{
    public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int? Quantity { get; set; }

    public DateTime OrderDate { get; set; }

        public int PartnerId { get; set; }

    public float? TotalCost { get; set; }

        public virtual Partner Partner { get; set; } = null!;
}
