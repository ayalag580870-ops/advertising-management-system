using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class DescSizesTbl
    {
        public DescSizesTbl()
        {
            PriceListTbls = new HashSet<PriceListTbl>();
            SizesTbls = new HashSet<SizesTbl>();
        }

        public int DescriptionSizeId { get; set; }
        public string? DescriptionSize { get; set; }

        public virtual ICollection<PriceListTbl> PriceListTbls { get; set; }
        public virtual ICollection<SizesTbl> SizesTbls { get; set; }
    }
}
