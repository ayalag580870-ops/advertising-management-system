using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class PaymentMethodsTbl
    {
        public PaymentMethodsTbl()
        {
            PaymentsTbls = new HashSet<PaymentsTbl>();
        }

        public int PaymentMethodId { get; set; }
        public string PaymentMethodDescription { get; set; } = null!;

        public virtual ICollection<PaymentsTbl> PaymentsTbls { get; set; }
    }
}
