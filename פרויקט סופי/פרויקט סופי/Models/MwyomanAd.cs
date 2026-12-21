using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class MwyomanAd
    {
        public DateTime DateCompletion { get; set; }
        public string UserName { get; set; } = null!;
        public int ApprovalId { get; set; }
        public string? Statusad { get; set; }
        public string DescriptionStatusApproval { get; set; } = null!;
        public string? Note { get; set; }
        public int AdId { get; set; }
        public int DatePublicatioId { get; set; }
        public int ApprovalId1 { get; set; }
    }
}
