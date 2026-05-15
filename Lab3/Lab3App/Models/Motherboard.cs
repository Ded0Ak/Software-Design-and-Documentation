namespace HardwareStore.Models
{
    public class Motherboard : Product
    {
        public string SocketType { get; set; }
        public string FormFactor { get; set; }
        public string RamType { get; set; }

        public Motherboard(string sku, string name, decimal price, string manufacturer,
                           string socketType, string formFactor, string ramType)
            : base(sku, name, price, manufacturer)
        {
            SocketType = socketType;
            FormFactor = formFactor;
            RamType = ramType;
        }

        public override string GetDetails()
        {
            return $"{Name} ({SocketType}, {FormFactor}, {RamType})";
        }
    }
}
