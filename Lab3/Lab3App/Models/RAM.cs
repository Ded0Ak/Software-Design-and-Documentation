namespace HardwareStore.Models
{
    public class RAM : Product
    {
        public int CapacityGb { get; set; }
        public string Type { get; set; }
        public int FrequencyMHz { get; set; }

        public RAM(string sku, string name, decimal price, string manufacturer,
                   int capacityGb, string type, int frequencyMHz)
            : base(sku, name, price, manufacturer)
        {
            CapacityGb = capacityGb;
            Type = type;
            FrequencyMHz = frequencyMHz;
        }

        public override string GetDetails()
        {
            return $"{Name} ({CapacityGb}GB {Type}, {FrequencyMHz} MHz)";
        }
    }
}
