using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class UsersMeansOfCommunicationTbl
    {
        public int MeansOfCommunicationId { get; set; }
        public int UserId { get; set; }
        public int MeansOfCommunicationTypeId { get; set; }
        public string? Content { get; set; }
        public bool? Main { get; set; }

        public virtual MeansOfCommunicationTypesTbl MeansOfCommunicationType { get; set; } = null!;
        public virtual UsersTbl User { get; set; } = null!;
    }
}
