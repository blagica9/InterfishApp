using Interfish.Domain.Domain;

namespace Interfish.Domain.DTO;

public class ShoppingCartDTO
{
    public List<ProductInShoppingCart>? Products { get; set; }
    public double TotalPrice { get; set; }
}
