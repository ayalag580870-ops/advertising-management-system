using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class MwGetAdsDetailsView
    {
        public int AdId { get; set; }
        public string? Kategory { get; set; }
        public string? Status { get; set; }
        public string? Size { get; set; }
        public string? Location { get; set; }
        public int DatePublicatioId { get; set; }
        public DateTime? Date { get; set; }
        public int CustomerId { get; set; }
    }
}
