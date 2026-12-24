using System;
using System.Collections.Generic;

namespace final;

public partial class Partner
{
    public int PartnerId { get; set; }

    public string PartnerName { get; set; } = null!;

    public string? Adress { get; set; }

    public string? Phone { get; set; }

        public string? Inn { get; set; }

        public string? Type { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
