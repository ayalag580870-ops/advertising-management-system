using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class MeansOfCommunicationTypesTbl
    {
        public MeansOfCommunicationTypesTbl()
        {
            CustomersMeansOfCommunicationTbls = new HashSet<CustomersMeansOfCommunicationTbl>();
            UsersMeansOfCommunicationTbls = new HashSet<UsersMeansOfCommunicationTbl>();
        }

        public int MeansOfCommunicationTypeId { get; set; }
        public string MeansOfCommunicationTypeDescription { get; set; } = null!;

        public virtual ICollection<CustomersMeansOfCommunicationTbl> CustomersMeansOfCommunicationTbls { get; set; }
        public virtual ICollection<UsersMeansOfCommunicationTbl> UsersMeansOfCommunicationTbls { get; set; }
    }
}
