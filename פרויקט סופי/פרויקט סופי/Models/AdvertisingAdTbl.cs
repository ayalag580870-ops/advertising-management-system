using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class AdvertisingAdTbl
    {
        public AdvertisingAdTbl()
        {
            ApprovalsAdTbls = new HashSet<ApprovalsAdTbl>();
            EngagedTbls = new HashSet<EngagedTbl>();
            PublicatioDatesTbls = new HashSet<PublicatioDatesTbl>();
        }

        public int AdvertisingAdId { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public string? Content { get; set; }
        public int StatusAd { get; set; }
        public int? AdTypeId { get; set; }
        public string? AdName { get; set; }
        public string? Note { get; set; }
        public int? SizeId { get; set; }
        public int? LocationId { get; set; }
        public int? SectionId { get; set; }
        public bool? Deployment { get; set; }
        public bool? Bold { get; set; }

        public virtual AdTypesTbl? AdType { get; set; }
        public virtual CustomersTbl Customer { get; set; } = null!;
        public virtual LocationTbl? Location { get; set; }
        public virtual SectionsTbl? Section { get; set; }
        public virtual StatusAdTbl StatusAdNavigation { get; set; } = null!;
        public virtual ICollection<ApprovalsAdTbl> ApprovalsAdTbls { get; set; }
        public virtual ICollection<EngagedTbl> EngagedTbls { get; set; }
        public virtual ICollection<PublicatioDatesTbl> PublicatioDatesTbls { get; set; }
    }
}
