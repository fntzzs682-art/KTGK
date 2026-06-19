using KTGK.Data;
using KTGK.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Controllers
{
    public class RoomTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RoomTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.RoomTypes.ToListAsync());
        }

        // GET: RoomTypes/Create
        public IActionResult Create() => View();

        // POST: RoomTypes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] RoomType_BCS240030 roomType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(roomType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        // GET: RoomTypes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy loại phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        // POST: RoomTypes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] RoomType_BCS240030 roomType)
        {
            if (id != roomType.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(roomType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(roomType);
        }

        // GET: RoomTypes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy loại phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            // Chức năng 5: cảnh báo trước nếu đang có phòng dùng
            bool isInUse = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);
            ViewBag.IsInUse = isInUse;

            return View(roomType);
        }

        // POST: RoomTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Chức năng 5: Không cho phép xóa loại phòng đang có phòng sử dụng
            bool isInUse = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);
            if (isInUse)
            {
                TempData["ErrorMessage"] = "Không thể xóa loại phòng này vì đang có phòng sử dụng.";
                return RedirectToAction(nameof(Index));
            }

            var roomType = await _context.RoomTypes.FindAsync(id);
            if (roomType != null)
            {
                _context.RoomTypes.Remove(roomType);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
