using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomersTypesTbl
    {
        public CustomersTypesTbl()
        {
            CustomersTbls = new HashSet<CustomersTbl>();
        }

        public int CustomersTypeId { get; set; }
        public string CustomersTypeDescription { get; set; } = null!;

        public virtual ICollection<CustomersTbl> CustomersTbls { get; set; }
    }
}
