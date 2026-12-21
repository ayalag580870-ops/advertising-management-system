namespace פרויקט_סופי.Models
{
    public class contentAndName
    {
        public int adId { get; set; }
        public string content { get; set; }
        public string ad_name { get; set; }

        public int adTypeId { get; set; }

        public int? size { get; set; }


        public int? location { get; set; }

        public bool? bold { get; set; }

        public int? section { get; set; }
    }
}
