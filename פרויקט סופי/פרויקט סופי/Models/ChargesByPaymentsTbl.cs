using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class ChargesByPaymentsTbl
    {
        public int ChargeByPaymentsId { get; set; }
        public int CustomerChargeId { get; set; }
        public int PaymentId { get; set; }
        public decimal? Sum { get; set; }

        public virtual CustomerChargesTbl CustomerCharge { get; set; } = null!;
        public virtual PaymentsTbl Payment { get; set; } = null!;
    }
}
