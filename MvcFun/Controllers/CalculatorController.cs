using Microsoft.AspNetCore.Mvc;
using MvcFun.Models;

namespace MvcFun.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View(new CalculatorViewModel());

        [HttpPost]
        public IActionResult Index(CalculatorViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            vm.Error = null;
            switch (vm.Operation)
            {
                case "Add":       vm.Result = vm.A + vm.B; break;
                case "Subtract":  vm.Result = vm.A - vm.B; break;
                case "Divide":
                    if (Math.Abs(vm.B) < 1e-12) { vm.Error = "Cannot divide by zero."; break; }
                    vm.Result = vm.A / vm.B; break;
                default:
                    vm.Error = "Unknown operation."; break;
            }
            return View(vm);
        }

        // Optional: quick query endpoints
        [HttpGet("/calc/add")]      public IActionResult Add(double a, double b)      => Content((a + b).ToString());
        [HttpGet("/calc/subtract")] public IActionResult Sub(double a, double b)      => Content((a - b).ToString());
        [HttpGet("/calc/divide")]   public IActionResult Div(double a, double b)     
            => b == 0 ? BadRequest("Cannot divide by zero.") : Content((a / b).ToString());
    }
}
