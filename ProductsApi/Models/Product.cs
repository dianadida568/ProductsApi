namespace ProductsApi.Models
{
    public class Product
    {
        public int id { get; set; }
        public bool inStock { get; set; }
        public required string name { get; set; }
    }
}
