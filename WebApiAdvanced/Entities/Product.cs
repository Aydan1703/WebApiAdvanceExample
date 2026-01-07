using WebApiAdvanced.Entities.Common;

namespace WebApiAdvanced.Entities
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public double Price {  get; set; }
        public string Description { get; set; }
        public Guid CategoryID { get; set; }
        public Category Category { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public object Brand { get; internal set; }
    }
}
