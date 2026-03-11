using System.ComponentModel.DataAnnotations;


namespace Interfish.Domain.Domain
{
    public class Product : BaseEntity
    {
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public string? ProductImage { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public int Rating { get; set; }
        public virtual ICollection<ProductInShoppingCart>? ProductInShoppingCarts { get; set; }
        public virtual IEnumerable<ProductInOrder>? ProductsInOrder { get; set; }
    }
}
