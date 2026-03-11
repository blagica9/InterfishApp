using Interfish.Domain;
using Interfish.Domain.Identity;

namespace Interfish.Domain.Domain
{
    public class Order : BaseEntity
    {
        public string userId { get; set; }
        public ApplicationUser Owner { get; set; }
        public IEnumerable<ProductInOrder> ProductsInOrder { get; set; }
    }
}