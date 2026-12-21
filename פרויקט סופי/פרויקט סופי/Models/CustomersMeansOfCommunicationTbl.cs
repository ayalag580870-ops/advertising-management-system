using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomersMeansOfCommunicationTbl
    {
        public int MeansOfCommunicationId { get; set; }
        public int CustomerId { get; set; }
        public int MeansOfCommunicationTypeId { get; set; }
        public string? Content { get; set; }
        public bool? Main { get; set; }

        public virtual CustomersTbl Customer { get; set; } = null!;
        public virtual MeansOfCommunicationTypesTbl MeansOfCommunicationType { get; set; } = null!;
    }
}
