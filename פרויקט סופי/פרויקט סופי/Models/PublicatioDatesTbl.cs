using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class PublicatioDatesTbl
    {
        public PublicatioDatesTbl()
        {
            ApprovalsAdTbls = new HashSet<ApprovalsAdTbl>();
            CustomerChargesTbls = new HashSet<CustomerChargesTbl>();
        }

        public int DatePublicatioId { get; set; }
        public int AdId { get; set; }
        public DateTime? Date { get; set; }
        public int StatusAd { get; set; }
        public decimal? Price { get; set; }
        public int? PriceId { get; set; }

        public virtual AdvertisingAdTbl Ad { get; set; } = null!;
        public virtual StatusAdTbl StatusAdNavigation { get; set; } = null!;
        public virtual ICollection<ApprovalsAdTbl> ApprovalsAdTbls { get; set; }
        public virtual ICollection<CustomerChargesTbl> CustomerChargesTbls { get; set; }
    }
}
