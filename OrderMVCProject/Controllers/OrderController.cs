using Microsoft.AspNetCore.Mvc;
using OrderMVCProject.Models;

namespace OrderMVCProject.Controllers
{
    public class OrderController : Controller
    {
        private readonly HttpClient _httpClient;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5172/"); // API URL
        }

        public async Task<IActionResult> Index()
        {
            // API se latest orders + grand total fetch karo
            var response = await _httpClient.GetFromJsonAsync<OrderResponseViewModel>("api/order/fetch");
            return View(response);
        }

        public async Task<IActionResult> History(string orderNumber)
        {
            var response = await _httpClient.GetFromJsonAsync<List<OrderHistoryViewModel>>($"api/order/history/{orderNumber}");
            return View(response);
        }
    }
}
