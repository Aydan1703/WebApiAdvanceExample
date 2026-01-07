using WebApiAdvanced.Entities.Common;

namespace WebApiAdvanced.Entities
{
    public class OrderItem : BaseEntity
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public Guid OrderID { get; set; }
        public Order Order { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

    }
}
