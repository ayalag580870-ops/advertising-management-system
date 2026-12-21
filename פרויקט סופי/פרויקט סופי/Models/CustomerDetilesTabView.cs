using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomerDetilesTabView
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string CustomerType { get; set; } = null!;
        public string Identification { get; set; } = null!;
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? HouseNumber { get; set; }
        public string? DetilesInvoice { get; set; }
        public string? ContactDetails { get; set; }
    }
}
