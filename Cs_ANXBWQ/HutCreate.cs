namespace Cs_ANXBWQ
{
    public class HutCreate
    {
        public int RegionId { get; set; }
        public string Name { get; set; } = "";
        public decimal Lat { get; set; }
        public decimal Lon { get; set; }
        public int? Capacity { get; set; }
        public string? Phone { get; set; }
    }
}
