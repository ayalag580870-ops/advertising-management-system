using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class OuterCollectionView
    {
        public int CustomerId { get; set; }
        public string? BillingDate { get; set; }
        public decimal? Sum { get; set; }
        public string? CustomerName { get; set; }
        public string? ContactDetails { get; set; }
        public decimal? CreditCardBalance { get; set; }
    }
}
