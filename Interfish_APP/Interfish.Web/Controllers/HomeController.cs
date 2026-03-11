using Interfish.Domain;
using Interfish.Web.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Interfish.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger,IProductService productService)
        {
            _logger = logger;
            _productService = productService;

        }

        public IActionResult Index()
        {
            var popularProducts = _productService.GetMostPopularProducts(3);
            return View(popularProducts);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        

       
    }
}
