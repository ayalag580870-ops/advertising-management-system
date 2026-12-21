using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class StatusApprovalTbl
    {
        public StatusApprovalTbl()
        {
            ApprovalsAdTbls = new HashSet<ApprovalsAdTbl>();
        }

        public int StatusApprovalId { get; set; }
        public string DescriptionStatusApproval { get; set; } = null!;

        public virtual ICollection<ApprovalsAdTbl> ApprovalsAdTbls { get; set; }
    }
}
