using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomersView
    {
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? ContactDetails { get; set; }
        public int GeneralAdCount { get; set; }
        public int AwaitingPublicationAdCount { get; set; }
        public decimal DebtForCustomer { get; set; }
        public decimal? CustomerCreditBalance { get; set; }
    }
}
