using dethimau.Models;
using Microsoft.AspNetCore.Mvc;

namespace dethimau.ViewComponents
{
    public class LoaiTaiSanViewComponent : ViewComponent
    {
        private readonly QltaiSanContext _db;

        public LoaiTaiSanViewComponent(QltaiSanContext db)
        {
            _db = db;
        }

        public IViewComponentResult Invoke()
        {
            var dsLoaiTaiSan = _db.LoaiTaiSans.ToList();
            return View(dsLoaiTaiSan);

            //return View("~/Views/Shared/Components/LoaiTaiSan/Default.cshtml",dsLoaiTaiSan);
        }
    }
}
