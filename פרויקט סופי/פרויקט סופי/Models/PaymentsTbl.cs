using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class PaymentsTbl
    {
        public PaymentsTbl()
        {
            ChargesByPaymentsTbls = new HashSet<ChargesByPaymentsTbl>();
        }

        public int PaymentId { get; set; }
        public int CustomerId { get; set; }
        public decimal DebitAmount { get; set; }
        public int PaymentMethodId { get; set; }
        public string? Detiles { get; set; }
        public DateTime? Date { get; set; }
        public int UserId { get; set; }

        public virtual CustomersTbl Customer { get; set; } = null!;
        public virtual PaymentMethodsTbl PaymentMethod { get; set; } = null!;
        public virtual UsersTbl User { get; set; } = null!;
        public virtual ICollection<ChargesByPaymentsTbl> ChargesByPaymentsTbls { get; set; }
    }
}
