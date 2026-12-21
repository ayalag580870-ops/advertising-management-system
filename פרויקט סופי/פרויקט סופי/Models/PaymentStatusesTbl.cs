using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class PaymentStatusesTbl
    {
        public PaymentStatusesTbl()
        {
            CustomerChargesTbls = new HashSet<CustomerChargesTbl>();
        }

        public int PaymentStatusId { get; set; }
        public string PaymentStatusDescription { get; set; } = null!;

        public virtual ICollection<CustomerChargesTbl> CustomerChargesTbls { get; set; }
    }
}
