using CosmeticServer.API.Data.Entities.Common;
using System.ComponentModel;

namespace CosmeticServer.API.Data.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Price { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

    }
}
