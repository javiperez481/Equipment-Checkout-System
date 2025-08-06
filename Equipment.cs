namespace EquipmentCheckoutSystem
{
    public class Equipment
    {
        public string Name { get; set; }
        public bool IsAvailable { get; set; }

        public Equipment(string name)
        {
            Name = name;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return Name + (IsAvailable ? " (Available)" : " (Checked Out)");
        }
    }
}
// This class represents an equipment item in the checkout system.