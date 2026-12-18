using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using dethimau.Models;

namespace dethimau.Controllers
{
    public class TaiSansController : Controller
    {
        private readonly QltaiSanContext _context;

        public TaiSansController(QltaiSanContext context)
        {
            _context = context;
        }

        // GET: TaiSans
        public async Task<IActionResult> Index()
        {
            var qltaiSanContext = _context.TaiSans.Include(t => t.MaLoaiNavigation);
            return View(await qltaiSanContext.ToListAsync());
        }

        // GET: TaiSans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiSan = await _context.TaiSans
                .Include(t => t.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaTs == id);
            if (taiSan == null)
            {
                return NotFound();
            }

            return View(taiSan);
        }

        // GET: TaiSans/Create
        public IActionResult Create()
        {
            ViewData["MaLoai"] = new SelectList(_context.LoaiTaiSans, "MaLoai", "TenLoai");
            return View();
        }

        //POST: TaiSans/Create
        //To protect from overposting attacks, enable the specific properties you want to bind to.
        //For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

       [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaTs,MaLoai,TenTs,NguyenGia,Anh")] TaiSan taiSan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(taiSan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiTaiSans, "MaLoai", "TenLoai", taiSan.MaLoai);
            return View(taiSan);
        }

        // GET: TaiSans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiSan = await _context.TaiSans.FindAsync(id);
            if (taiSan == null)
            {
                return NotFound();
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiTaiSans, "MaLoai", "MaLoai", taiSan.MaLoai);
            return View(taiSan);
        }

        // POST: TaiSans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaTs,MaLoai,TenTs,NguyenGia,Anh")] TaiSan taiSan)
        {
            if (id != taiSan.MaTs)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(taiSan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaiSanExists(taiSan.MaTs))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiTaiSans, "MaLoai", "MaLoai", taiSan.MaLoai);
            return View(taiSan);
        }

        // GET: TaiSans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var taiSan = await _context.TaiSans
                .Include(t => t.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaTs == id);
            if (taiSan == null)
            {
                return NotFound();
            }

            return View(taiSan);
        }

        // POST: TaiSans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taiSan = await _context.TaiSans.FindAsync(id);
            if (taiSan != null)
            {
                _context.TaiSans.Remove(taiSan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TaiSanExists(int id)
        {
            return _context.TaiSans.Any(e => e.MaTs == id);
        }
    }
}
