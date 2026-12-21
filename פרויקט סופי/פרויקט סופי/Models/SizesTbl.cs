using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class SizesTbl
    {
        public int SizeId { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public bool? Along { get; set; }
        public int DescriptionSizeId { get; set; }

        public virtual DescSizesTbl DescriptionSize { get; set; } = null!;
    }
}
