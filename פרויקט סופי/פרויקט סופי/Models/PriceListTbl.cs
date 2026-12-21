using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class PriceListTbl
    {
        public int PriceId { get; set; }
        public int? AdTypeId { get; set; }
        public int? SizeId { get; set; }
        public int? LocationId { get; set; }
        public int? SectionId { get; set; }
        public bool? Bold { get; set; }
        public decimal? Price { get; set; }

        public virtual DescSizesTbl? Size { get; set; }
    }
}
