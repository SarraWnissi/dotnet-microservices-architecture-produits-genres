namespace ProductsAPI.Models
{
    public class Product
    {
        public string Name { get; set; }=string.Empty;
        public int ProductId { get; set; }
        public int stockQte {  get; set; }
        public double Price { get; set; }
    }
}
