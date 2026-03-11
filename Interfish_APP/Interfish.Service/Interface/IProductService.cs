using Interfish.Domain;
using Interfish.Domain.Domain;


namespace Interfish.Web.Service.Interface
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
        Product GetDetailsForProduct(Guid? id);
        void CreateNewProduct(Product p);
        void UpdateExistingProduct(Product p);
        void DeleteProduct(Guid id);
        List<Product> GetMostPopularProducts(int count);

    }
}
