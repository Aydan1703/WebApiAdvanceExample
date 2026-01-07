using WebApiAdvanced.Entities.Common;

namespace WebApiAdvanced.Entities
{
    public class Order : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public List<OrderItem> OrderItems { get; set; }

    }
}
