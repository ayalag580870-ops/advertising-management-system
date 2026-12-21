using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomerChargesTabView
    {
        public int CustomerId { get; set; }
        public int AdId { get; set; }
        public DateTime BillingDate { get; set; }
        public string? Size { get; set; }
        public string? Location { get; set; }
        public decimal? Price { get; set; }
        public string Status { get; set; } = null!;
    }
}
