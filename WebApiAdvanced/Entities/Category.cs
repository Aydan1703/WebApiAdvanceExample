using WebApiAdvanced.Entities.Common;

namespace WebApiAdvanced.Entities;

public class Category:BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Product> Products { get; set; }

}
