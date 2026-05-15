namespace HardwareStore.Models
{
    public class CPU : Product
    {
        public string Socket { get; set; }
        public int CoreCount { get; set; }
        public double FrequencyGHz { get; set; }

        public CPU(string sku, string name, decimal price, string manufacturer,
                   string socket, int coreCount, double frequencyGHz)
            : base(sku, name, price, manufacturer)
        {
            Socket = socket;
            CoreCount = coreCount;
            FrequencyGHz = frequencyGHz;
        }

        public override string GetDetails()
        {
            return $"{Name} ({Socket}, {CoreCount} cores, {FrequencyGHz} GHz)";
        }
    }
}
