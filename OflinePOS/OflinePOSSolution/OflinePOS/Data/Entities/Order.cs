using SQLite;

namespace OflinePOS.Data.Entities
{
    public class Order
    {
        [PrimaryKey, AutoIncrement]
        public long Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int TotalItemsCount { get; set; }
        public int TotalAmountPaid { get; set; }
        public string PaymentMethod { get; set; } = null!; // Cash Or Online

    }
}
