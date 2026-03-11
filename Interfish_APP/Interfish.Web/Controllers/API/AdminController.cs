using Interfish.Domain.Domain;
using Interfish.Domain.Identity;
using Interfish.Web.Models.DTO;
using Interfish.Web.Service.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Interfish.Web.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : Controller
    {


        private readonly IOrderService _orderService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IProductService _productService;
        public AdminController(IOrderService orderService, UserManager<ApplicationUser> userManager, IProductService productService)
        {
            _orderService = orderService;
            this.userManager = userManager;
            this._productService = productService;
        }

        [HttpGet("[action]")]
        public List<Order> GetAllOrders()
        {
            return _orderService.GetAllOrders();
        }

        [HttpPost("[action]")]
        public Order GetDetailsForOrder(BaseEntity model)
        {
            return _orderService.GetDetailsForOrder(model);
        }
        [HttpPost("[action]")]
        public bool ImportProducts(List<Product> model)
        {
            bool status = true;

            foreach (var product in model)
            {
                var productCheck = _productService
                       .GetAllProducts()
                      .FirstOrDefault(p => p.ProductName == product.ProductName);

                if (productCheck == null)
                {
                    var newProduct = new Product
                    {
                        ProductName = product.ProductName,
                        ProductDescription = product.ProductDescription,
                        ProductImage = product.ProductImage,
                        Price = product.Price,
                        Rating = product.Rating
                    };

                    _productService.CreateNewProduct(newProduct);
                }
                else
                {
                    continue;
                }
            }

            return status;
        }
    }
}

