using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class AdView
    {
        public int PublicationDateId { get; set; }
        public int AdId { get; set; }
        public DateTime? PublicationDate { get; set; }
        public string? SizeAndLocation { get; set; }
        public decimal? Price { get; set; }
        public string? CustomerName { get; set; }
        public string? ContactDetails { get; set; }
    }
}
