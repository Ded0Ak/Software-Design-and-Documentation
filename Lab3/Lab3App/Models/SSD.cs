namespace HardwareStore.Models
{
    public class SSD : Product
    {
        public int CapacityGb { get; set; }
        public string FormFactor { get; set; }
        public string Type { get; set; }

        public SSD(string sku, string name, decimal price, string manufacturer,
                   int capacityGb, string formFactor, string type)
            : base(sku, name, price, manufacturer)
        {
            CapacityGb = capacityGb;
            FormFactor = formFactor;
            Type = type;
        }

        public override string GetDetails()
        {
            return $"{Name} ({CapacityGb}GB {FormFactor} {Type})";
        }
    }
}
