using CosmeticServer.API.Data.Entities.Common;

namespace CosmeticServer.API.Data.Entities
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }

        public virtual List<Product> Product { get; set; }
    }
}
