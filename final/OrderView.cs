using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace final
{
    public class OrderView
    {
        public int OrderId { get; set; }
        public int PartnerId { get; set; }
        public string PartnerName { get; set; } = null!;
        public string? Adress { get; set; }
        public string? Phone { get; set; }
        public DateTime OrderDate { get; set; }
        public float? TotalCost { get; set; }
        public bool IsMatch { get; set; }
    }
}
