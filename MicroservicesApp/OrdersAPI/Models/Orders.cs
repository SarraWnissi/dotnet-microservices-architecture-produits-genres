namespace OrdersAPI.Models
{
    public class Orders
    {
        public int OrdersId { get; set; }
        public string OrderDate { get;set; }
        public string CustomerName{ get; set; }
        public int  ProductId { get; set; }
    }

}
