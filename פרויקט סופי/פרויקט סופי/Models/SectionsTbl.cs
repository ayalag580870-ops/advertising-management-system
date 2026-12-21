using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class SectionsTbl
    {
        public SectionsTbl()
        {
            AdvertisingAdTbls = new HashSet<AdvertisingAdTbl>();
            InverseParentSectionNavigation = new HashSet<SectionsTbl>();
        }

        public int SectionId { get; set; }
        public int? ParentSection { get; set; }
        public string SectionName { get; set; } = null!;

        public virtual SectionsTbl? ParentSectionNavigation { get; set; }
        public virtual ICollection<AdvertisingAdTbl> AdvertisingAdTbls { get; set; }
        public virtual ICollection<SectionsTbl> InverseParentSectionNavigation { get; set; }
    }
}
