using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class RolesTbl
    {
        public RolesTbl()
        {
            ApprovalsTbls = new HashSet<ApprovalsTbl>();
            UsersTbls = new HashSet<UsersTbl>();
        }

        public int RoleId { get; set; }
        public string DescriptionRole { get; set; } = null!;

        public virtual ICollection<ApprovalsTbl> ApprovalsTbls { get; set; }
        public virtual ICollection<UsersTbl> UsersTbls { get; set; }
    }
}
