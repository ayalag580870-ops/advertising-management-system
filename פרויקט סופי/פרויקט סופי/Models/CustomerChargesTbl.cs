using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomerChargesTbl
    {
        public CustomerChargesTbl()
        {
            ChargesByPaymentsTbls = new HashSet<ChargesByPaymentsTbl>();
        }

        public int CustomerChargeId { get; set; }
        public int CustomerId { get; set; }
        public decimal DebitAmount { get; set; }
        public DateTime Date { get; set; }
        public int PaymentStatusId { get; set; }
        public int? PublicationDateId { get; set; }
        public decimal BalancePayment { get; set; }

        public virtual CustomersTbl Customer { get; set; } = null!;
        public virtual PaymentStatusesTbl PaymentStatus { get; set; } = null!;
        public virtual PublicatioDatesTbl? PublicationDate { get; set; }
        public virtual ICollection<ChargesByPaymentsTbl> ChargesByPaymentsTbls { get; set; }
    }
}
