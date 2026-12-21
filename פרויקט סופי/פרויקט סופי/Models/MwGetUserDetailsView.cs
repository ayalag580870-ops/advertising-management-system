using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class MwGetUserDetailsView
    {
        public string? FullName { get; set; }
        public string UserName { get; set; } = null!;
        public string DescriptionRole { get; set; } = null!;
        public DateTime? LastDate { get; set; }
        public string? MainCommunication { get; set; }
        public string Password { get; set; } = null!;
        public int UserId { get; set; }
    }
}
