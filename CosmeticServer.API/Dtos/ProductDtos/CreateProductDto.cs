namespace CosmeticServer.API.Dtos.ProductDtos
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string Price { get; set; }
        public int CategoryId { get; set; }
    }
}
