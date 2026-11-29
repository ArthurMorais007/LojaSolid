using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrincípioSolid.Models;
using PrincípioSolid.Services;

namespace PrincípioSolid.Controllers
{
    public class HomeController : Controller
    {
        private readonly CheckoutService _checkoutService;

        public HomeController(CheckoutService checkoutService)
        {
            _checkoutService = checkoutService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CheckoutViewModel());
        }

        [HttpPost]
        public IActionResult Index(string produto, decimal valor)
        {
            try
            {
                var compra = _checkoutService.FinalizarCompra(produto, valor);
                return View(compra);
            }
            catch (ArgumentException ex)
            {
                ViewBag.Erro = ex.Message;
                return View(new CheckoutViewModel { Produto = produto, ValorOriginal = valor });
            }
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