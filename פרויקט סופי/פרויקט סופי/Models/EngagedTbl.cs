using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class EngagedTbl
    {
        public int EngagedId { get; set; }
        public int AdId { get; set; }
        public string? GroomFname { get; set; }
        public string? GroomLname { get; set; }
        public string? ParentGroom { get; set; }
        public string? Yeshiva { get; set; }
        public string? AddresGroom { get; set; }
        public string? BrideFname { get; set; }
        public string? BrideLname { get; set; }
        public string? ParentBride { get; set; }
        public string? Seminar { get; set; }
        public string? AddressBride { get; set; }
        public string? EngagedDate { get; set; }

        public virtual AdvertisingAdTbl Ad { get; set; } = null!;
    }
}
