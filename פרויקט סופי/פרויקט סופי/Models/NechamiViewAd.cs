using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class NechamiViewAd
    {
        public int AdId { get; set; }
        public string Ategory { get; set; } = null!;
        public string? Size { get; set; }
        public string? Location { get; set; }
        public string? Customer { get; set; }
        public string? Status { get; set; }
        public DateTime? Date { get; set; }
    }
}
