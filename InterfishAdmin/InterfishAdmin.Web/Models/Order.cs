namespace InterfishAdmin.Web.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public string userId { get; set; }
        public ApplicationUser Owner { get; set; }
        public IEnumerable<ProductInOrder> ProductsInOrder { get; set; }
    }
}
