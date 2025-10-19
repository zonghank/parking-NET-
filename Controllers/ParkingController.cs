// Controllers/ParkingController.cs
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Models;

namespace ParkingSystem.Controllers
{
    public class ParkingController : Controller
    {
        private const decimal RatePerHalfHour = 300m;

        public IActionResult Index()
        {
            return View(new ParkingCalculation());
        }

        [HttpPost]
        public IActionResult Calculate(ParkingCalculation model)
        {
            if (ModelState.IsValid)
            {
                if (model.EndTime <= model.StartTime)
                {
                    ModelState.AddModelError("", "結束時間必須大於開始時間");
                    return View("Index", model);
                }

                var duration = model.EndTime - model.StartTime;
                var totalMinutes = duration.TotalMinutes;
                
                // 計算需要多少個半小時（無條件進位）
                var halfHours = Math.Ceiling(totalMinutes / 30);
                
                model.TotalFee = (decimal)halfHours * RatePerHalfHour;
                model.Duration = duration;
                model.IsCalculated = true;
            }

            return View("Index", model);
        }
    }
}