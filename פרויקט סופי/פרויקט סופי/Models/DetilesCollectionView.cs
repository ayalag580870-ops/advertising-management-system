using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class DetilesCollectionView
    {
        public int CustomerId { get; set; }
        public DateTime? PublicationDate { get; set; }
        public DateTime BillingDate { get; set; }
        public int AdId { get; set; }
        public string? SizeAndLocation { get; set; }
        public decimal? Price { get; set; }
        public decimal BalancePayment { get; set; }
    }
}
