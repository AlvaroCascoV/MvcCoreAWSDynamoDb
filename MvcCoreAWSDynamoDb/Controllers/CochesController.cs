using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSDynamoDb.Models;
using MvcCoreAWSDynamoDb.Services;

namespace MvcCoreAWSDynamoDb.Controllers
{
    public class CochesController : Controller
    {
        private ServiceDynamoDb service;

        public CochesController(ServiceDynamoDb service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<Coche> cars = await this.service.GetCochesAsync();
            return View(cars);
        }

        public async Task<IActionResult> Details(int idCoche)
        {
            Coche car = await this.service.FindCocheAsync(idCoche);
            return View(car);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Coche coche, string motor, string tipo, int caballos, int potencia)
        {
            if (motor != null)
            {
                coche.Motor = new Motor
                {
                    Tipo = tipo,
                    Caballos = caballos,
                    Potencia = potencia
                };
            }
            await this.service.CreateCocheAsync(coche);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int idCoche)
        {
            await this.service.DeleteCocheAsync(idCoche);
            return RedirectToAction("Index");
        }

        public IActionResult Buscador()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Buscador(string marca)
        {
            List<Coche> cars = await this.service.GetCochesMarcaAsync(marca);
            return View(cars);
        }
    }
}
