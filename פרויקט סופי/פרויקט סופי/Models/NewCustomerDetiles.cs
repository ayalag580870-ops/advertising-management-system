namespace פרויקט_סופי.Models
{
    public class NewCustomerDetiles
    {
        public string customerName { get; set; }
        public string customerType { get; set; }
        public string identification { get; set; }
        public string city { get; set; }
        public string street { get; set; }
        public int houseNumber { get; set; }
        public MeansCommunication[] meansCommunication { get; set; }
        public string nameForInvoice { get; set; }
        public string cityForInvoice { get; set; }
        public string streetForInvoice { get; set; }
        public string houseNumberForInvoice { get; set; }
    }
}
