using System;
using System.Collections.Generic;

namespace פרויקט_סופי.Models
{
    public partial class CustomersTbl
    {
        public CustomersTbl()
        {
            AdvertisingAdTbls = new HashSet<AdvertisingAdTbl>();
            CustomerChargesTbls = new HashSet<CustomerChargesTbl>();
            CustomersMeansOfCommunicationTbls = new HashSet<CustomersMeansOfCommunicationTbl>();
            PaymentsTbls = new HashSet<PaymentsTbl>();
        }

        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int CustomersTypeId { get; set; }
        public string Identification { get; set; } = null!;
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? HouseNumber { get; set; }
        public decimal? CustomerCreditBalance { get; set; }
        public string? InvoiceDetails { get; set; }

        public virtual CustomersTypesTbl CustomersType { get; set; } = null!;
        public virtual ICollection<AdvertisingAdTbl> AdvertisingAdTbls { get; set; }
        public virtual ICollection<CustomerChargesTbl> CustomerChargesTbls { get; set; }
        public virtual ICollection<CustomersMeansOfCommunicationTbl> CustomersMeansOfCommunicationTbls { get; set; }
        public virtual ICollection<PaymentsTbl> PaymentsTbls { get; set; }
    }
}
