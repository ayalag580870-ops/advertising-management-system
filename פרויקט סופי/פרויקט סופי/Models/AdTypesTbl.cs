using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class AdTypesTbl
    {
        public AdTypesTbl()
        {
            AdvertisingAdTbls = new HashSet<AdvertisingAdTbl>();
        }

        public int AdTypeId { get; set; }
        public string AdTypeDescription { get; set; } = null!;

        public virtual ICollection<AdvertisingAdTbl> AdvertisingAdTbls { get; set; }
    }
}
