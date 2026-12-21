using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class ApprovalsTbl
    {
        public ApprovalsTbl()
        {
            ApprovalsAdTbls = new HashSet<ApprovalsAdTbl>();
        }

        public int ApprovalId { get; set; }
        public int RoleId { get; set; }
        public string Description { get; set; } = null!;
        public int DescriptionWaiting { get; set; }
        public string? DescriptionRejection { get; set; }
        public string? DescriptionApproval { get; set; }
        public bool? IfCertainDate { get; set; }
        public int StatusRejectionId { get; set; }
        public int StatusApprovalId { get; set; }

        public virtual StatusAdTbl DescriptionWaitingNavigation { get; set; } = null!;
        public virtual RolesTbl Role { get; set; } = null!;
        public virtual StatusAdTbl StatusApproval { get; set; } = null!;
        public virtual StatusAdTbl StatusRejection { get; set; } = null!;
        public virtual ICollection<ApprovalsAdTbl> ApprovalsAdTbls { get; set; }
    }
}
