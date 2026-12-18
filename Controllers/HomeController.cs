using dethimau.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace dethimau.Controllers
{
    public class HomeController : Controller
    {
        private readonly QltaiSanContext _db;

        public HomeController(QltaiSanContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var dsTaiSan = _db.TaiSans.Where(t => t.NguyenGia >= 20).ToList();
            return View(dsTaiSan);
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
        [HttpGet]
        public IActionResult LocTaiSan(int MaL)
        {
            var dsTaiSan = _db.TaiSans.Where(t => t.MaLoai == MaL).ToList();

            var tenLoai = _db.LoaiTaiSans.FirstOrDefault(t => t.MaLoai == MaL);
            ViewBag.Tieude = tenLoai != null ? tenLoai.TenLoai : "Pham Ngoc Khai";
            return PartialView("PhamNgocKhai_MainContent",dsTaiSan);
        }
        
    }
}
