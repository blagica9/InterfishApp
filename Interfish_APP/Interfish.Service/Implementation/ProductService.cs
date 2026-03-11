using Interfish.Domain;
using Interfish.Domain.Domain;
using Interfish.Web.Repository.Interface;
using Interfish.Web.Service.Interface;

namespace Interfish.Web.Service.Implementation
{

    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<ProductInShoppingCart> _productInShoppingCartRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRepository<ProductInOrder> _productInOrderRepository;

        public ProductService(IRepository<Product> productRepository, IRepository<ProductInShoppingCart> productInShoppingCartRepository, IUserRepository userRepository, IRepository<ProductInOrder> productInOrderRepository)
        {
            _productRepository = productRepository;
            _productInShoppingCartRepository = productInShoppingCartRepository;
            _userRepository = userRepository;
            _productInOrderRepository = productInOrderRepository;
        }

        public void CreateNewProduct(Product p)
        {
            _productRepository.Insert(p);
        }

        public void DeleteProduct(Guid id)
        {
            var product = _productRepository.Get(id);
            _productRepository.Delete(product);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAll().ToList();
        }

        public Product GetDetailsForProduct(Guid? id)
        {
            var product = _productRepository.Get(id);
            return product;
        }

       
            public List<Product> GetMostPopularProducts(int count)
        {
            var popularProductIds = _productInOrderRepository
                .GetAll()
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(count)
                .Select(x => x.ProductId)
                .ToList();

            var products = _productRepository
                .GetAll()
                .Where(p => popularProductIds.Contains(p.Id))
                .ToList();

            return popularProductIds
                .Select(id => products.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .ToList();
        }
        

        public void UpdateExistingProduct(Product p)
        {
            _productRepository.Update(p);
        }
    }
}
