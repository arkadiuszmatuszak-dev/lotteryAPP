using Microsoft.AspNetCore.Mvc;
using LotteryApp.Models;

namespace LotteryApp.Controllers
{
    public class HomeController : Controller
    {
        private static LotteryModel _lottery = new LotteryModel();

        public IActionResult Index()
        {
            return View(_lottery);
        }

        [HttpPost]
        public IActionResult SetMaxNumber(int maxNumber)
        {
            _lottery.SetMaxNumber(maxNumber);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DrawNumber()
        {
            _lottery.DrawNumber();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reset()
        {
            _lottery.Reset();
            return RedirectToAction("Index");
        }
    }
}