namespace HardwareStore.Models
{
    public class VideoCard : Product
    {
        public int VramCapacityGb { get; set; }
        public string VramType { get; set; }
        public int LengthMm { get; set; }

        public VideoCard(string sku, string name, decimal price, string manufacturer,
                         int vramCapacityGb, string vramType, int lengthMm)
            : base(sku, name, price, manufacturer)
        {
            VramCapacityGb = vramCapacityGb;
            VramType = vramType;
            LengthMm = lengthMm;
        }

        public override string GetDetails()
        {
            return $"{Name} ({VramCapacityGb}GB {VramType}, {LengthMm}mm)";
        }
    }
}
