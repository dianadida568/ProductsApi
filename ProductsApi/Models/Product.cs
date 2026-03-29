namespace ProductsApi.Models
{
    public class Product
    {
        public required int id { get; set; }
        public bool inStock { get; set;  }
        public string name { get; set; }
    }
}
