using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class LocationTbl
    {
        public LocationTbl()
        {
            AdvertisingAdTbls = new HashSet<AdvertisingAdTbl>();
        }

        public int LocationId { get; set; }
        public string LocationDescription { get; set; } = null!;

        public virtual ICollection<AdvertisingAdTbl> AdvertisingAdTbls { get; set; }
    }
}
