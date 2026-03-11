using ClosedXML.Excel;
using GemBox.Document;
using InterfishAdmin.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Json;
using System.Text;

namespace Interfish.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly string _baseUrl = "http://localhost:5039/api/Admin";

        public OrderController()
        {
            ComponentInfo.SetLicense("FREE-LIMITED-KEY");
        }

        public IActionResult Index()
        {
            using HttpClient client = new HttpClient();

            string url = $"{_baseUrl}/GetAllOrders";

            HttpResponseMessage response = client.GetAsync(url).Result;

            if (!response.IsSuccessStatusCode)
            {
                return View(new List<Order>());
            }

            var data = response.Content.ReadFromJsonAsync<List<Order>>().Result;

            return View(data ?? new List<Order>());
        }

        public IActionResult Details(string id)
        {
            using HttpClient client = new HttpClient();

            string url = $"{_baseUrl}/GetDetailsForOrder";

            var model = new
            {
                Id = id
            };

            HttpContent content = new StringContent(
                JsonConvert.SerializeObject(model),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = client.PostAsync(url, content).Result;

            if (!response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            var result = response.Content.ReadFromJsonAsync<Order>().Result;

            if (result == null)
            {
                return RedirectToAction("Index");
            }

            return View(result);
        }

        public FileContentResult CreateInvoice(string id)
        {
            using HttpClient client = new HttpClient();

            string url = $"{_baseUrl}/GetDetailsForOrder";

            var model = new
            {
                Id = id
            };

            HttpContent content = new StringContent(
                JsonConvert.SerializeObject(model),
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = client.PostAsync(url, content).Result;
            var result = response.Content.ReadFromJsonAsync<Order>().Result;

            if (result == null)
            {
                return File(Array.Empty<byte>(), "application/pdf", "ExportInvoice.pdf");
            }

            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Invoice.docx");
            var document = DocumentModel.Load(templatePath);

            document.Content.Replace("{{OrderNumber}}", result.Id.ToString());
            document.Content.Replace("{{UserName}}", result.Owner.UserName);

            StringBuilder sb = new StringBuilder();
            int total = 0;

            foreach (var item in result.ProductsInOrder)
            {
                sb.AppendLine(
                    "Product " + item.Product.ProductName +
                    " has quantity " + item.Quantity +
                    " with price " + item.Product.Price);

                total += item.Quantity * item.Product.Price;
            }

            document.Content.Replace("{{ProductList}}", sb.ToString());
            document.Content.Replace("{{TotalPrice}}", total + "$");

            using MemoryStream stream = new MemoryStream();
            document.Save(stream, new PdfSaveOptions());

            return File(stream.ToArray(), new PdfSaveOptions().ContentType, "ExportInvoice.pdf");
        }

        [HttpGet]
        public FileContentResult ExportAllOrders()
        {
            string fileName = "Orders.xlsx";
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            using XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet worksheet = workbook.Worksheets.Add("Orders");

            worksheet.Cell(1, 1).Value = "OrderID";
            worksheet.Cell(1, 2).Value = "Customer UserName";
            worksheet.Cell(1, 3).Value = "Total Price";

            using HttpClient client = new HttpClient();
            string url = $"{_baseUrl}/GetAllOrders";

            HttpResponseMessage response = client.GetAsync(url).Result;
            var data = response.Content.ReadFromJsonAsync<List<Order>>().Result ?? new List<Order>();

            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];

                worksheet.Cell(i + 2, 1).Value = item.Id.ToString();
                worksheet.Cell(i + 2, 2).Value = item.Owner.UserName;

                int total = 0;

                for (int j = 0; j < item.ProductsInOrder.Count(); j++)
                {
                    worksheet.Cell(1, 4 + j).Value = "Product - " + (j + 1);
                    worksheet.Cell(i + 2, 4 + j).Value = item.ProductsInOrder.ElementAt(j).Product.ProductName;

                    total += item.ProductsInOrder.ElementAt(j).Quantity *
                             item.ProductsInOrder.ElementAt(j).Product.Price;
                }

                worksheet.Cell(i + 2, 3).Value = total;
            }

            using MemoryStream stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(stream.ToArray(), contentType, fileName);
        }
    }
}