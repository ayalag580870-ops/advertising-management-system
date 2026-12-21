using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class MwyomanAdview
    {
        public DateTime DateCompletion { get; set; }
        public string UserName { get; set; } = null!;
        public string? Statusad { get; set; }
        public string Approval { get; set; } = null!;
        public string? Note { get; set; }
        public int AdId { get; set; }
        public int DatePublicatioId { get; set; }
        public bool? Canale { get; set; }
    }
}
