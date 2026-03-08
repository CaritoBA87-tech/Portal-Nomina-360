using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nomina.Web.Models;
using System.Diagnostics;

namespace Nomina.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly HttpClient _client;

        public HomeController(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("MiAPI");
        }

        public IActionResult Index()
        {
            return View();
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

        [HttpPost]
        public async Task<IActionResult> Calcular(decimal sueldo)
        {
            ViewBag.SueldoIngresado = sueldo;

            var response = await _client.PostAsJsonAsync("Impuestos", sueldo);

            if (response.IsSuccessStatusCode)
            {
                var resultadoAPI = await response.Content.ReadFromJsonAsync<decimal>();
                ViewBag.ResultadoFinal = resultadoAPI;
            }

            return View("Index");
        }

    }
}
