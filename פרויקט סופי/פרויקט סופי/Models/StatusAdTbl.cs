using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class StatusAdTbl
    {
        public StatusAdTbl()
        {
            AdvertisingAdTbls = new HashSet<AdvertisingAdTbl>();
            ApprovalsTblDescriptionWaitingNavigations = new HashSet<ApprovalsTbl>();
            ApprovalsTblStatusApprovals = new HashSet<ApprovalsTbl>();
            ApprovalsTblStatusRejections = new HashSet<ApprovalsTbl>();
            PublicatioDatesTbls = new HashSet<PublicatioDatesTbl>();
        }

        public int StatusAd { get; set; }
        public string DescriptionStatusAd { get; set; } = null!;

        public virtual ICollection<AdvertisingAdTbl> AdvertisingAdTbls { get; set; }
        public virtual ICollection<ApprovalsTbl> ApprovalsTblDescriptionWaitingNavigations { get; set; }
        public virtual ICollection<ApprovalsTbl> ApprovalsTblStatusApprovals { get; set; }
        public virtual ICollection<ApprovalsTbl> ApprovalsTblStatusRejections { get; set; }
        public virtual ICollection<PublicatioDatesTbl> PublicatioDatesTbls { get; set; }
    }
}
