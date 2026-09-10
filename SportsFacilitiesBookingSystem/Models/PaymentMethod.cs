namespace SportsFacilitiesBookingSystem.Models
{
    public class PaymentMethod
    {
        public int PaymentMethodID { get; set; }

        public string MethodName { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }
    }
}