using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class ApprovalsAdTbl
    {
        public int AdId { get; set; }
        public int DatePublicatioId { get; set; }
        public int ApprovalId { get; set; }
        public DateTime? DateCompletion { get; set; }
        public int? UserId { get; set; }
        public string? Note { get; set; }
        public int ApprovalId1 { get; set; }
        public int? StatusApprovalId { get; set; }

        public virtual AdvertisingAdTbl Ad { get; set; } = null!;
        public virtual ApprovalsTbl Approval { get; set; } = null!;
        public virtual PublicatioDatesTbl DatePublicatio { get; set; } = null!;
        public virtual StatusApprovalTbl? StatusApproval { get; set; }
        public virtual UsersTbl? User { get; set; }
    }
}
