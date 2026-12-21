using System.Runtime.Serialization;

namespace פרויקט_סופי.Models
{
    public class Charges
    {
        public int publicationDateId { get; set; }
        public int adId { get; set;}
        public DateTime publicationDate { get; set;}
        public string sizeAndLocation { get; set;}
        public int price { get; set;}
        public string customerName { get; set;}
        public string contactDetails { get; set;}
        public int? EditedPrice { get; set; }

    }
}
