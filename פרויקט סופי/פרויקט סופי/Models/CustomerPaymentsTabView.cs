using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomerPaymentsTabView
    {
        public int CustomerId { get; set; }
        public DateTime? Date { get; set; }
        public string? UserName { get; set; }
        public string TypeOfCollection { get; set; } = null!;
        public decimal Sum { get; set; }
        public string? Detiles { get; set; }
    }
}
