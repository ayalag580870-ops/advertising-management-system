using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class UsersTbl
    {
        public UsersTbl()
        {
            ApprovalsAdTbls = new HashSet<ApprovalsAdTbl>();
            PaymentsTbls = new HashSet<PaymentsTbl>();
            UsersMeansOfCommunicationTbls = new HashSet<UsersMeansOfCommunicationTbl>();
        }

        public int UserId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
        public DateTime? LastDate { get; set; }
        public string? FullName { get; set; }

        public virtual RolesTbl Role { get; set; } = null!;
        public virtual ICollection<ApprovalsAdTbl> ApprovalsAdTbls { get; set; }
        public virtual ICollection<PaymentsTbl> PaymentsTbls { get; set; }
        public virtual ICollection<UsersMeansOfCommunicationTbl> UsersMeansOfCommunicationTbls { get; set; }
    }
}
