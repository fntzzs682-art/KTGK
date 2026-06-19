using KTGK.Data;
using KTGK.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KTGK.Controllers
{
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Rooms
        // Chức năng 2 + 3: tìm kiếm, lọc, sắp xếp kết hợp; hiển thị giá/m2
        public async Task<IActionResult> Index(string? searchName, int? roomTypeId,
            bool? isAvailable, decimal? maxPrice, string? sortOrder)
        {
            // Dùng IQueryable -> EF dịch thành SQL, KHÔNG load hết rồi lọc bằng vòng lặp C#
            IQueryable<Room_BCS240030> query = _context.Rooms
                .Include(r => r.RoomType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchName))
            {
                query = query.Where(r => r.Name.Contains(searchName));
            }

            if (roomTypeId.HasValue)
            {
                query = query.Where(r => r.RoomTypeId == roomTypeId.Value);
            }

            if (isAvailable.HasValue)
            {
                query = query.Where(r => r.IsAvailable == isAvailable.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(r => r.Price <= maxPrice.Value);
            }

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(r => r.Price),
                "price_desc" => query.OrderByDescending(r => r.Price),
                "area_desc" => query.OrderByDescending(r => r.Area),
                _ => query.OrderBy(r => r.Id)
            };

            var rooms = await query.ToListAsync();

            var viewModel = new RoomListViewModel
            {
                Rooms = rooms,
                SearchName = searchName,
                RoomTypeId = roomTypeId,
                IsAvailable = isAvailable,
                MaxPrice = maxPrice,
                SortOrder = sortOrder,
                RoomTypeOptions = await _context.RoomTypes
                    .Select(rt => new SelectListItem { Value = rt.Id.ToString(), Text = rt.Name })
                    .ToListAsync()
            };

            // Chức năng 6: tìm kiếm không có kết quả -> báo cho View biết qua TempData/ViewBag
            if (!rooms.Any())
            {
                ViewBag.NoResultMessage = "Không tìm thấy phòng nào phù hợp với điều kiện tìm kiếm.";
            }

            return View(viewModel);
        }

        // GET: Rooms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .Include(r => r.RoomImages)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                // Chức năng 6: RoomId không tồn tại
                TempData["ErrorMessage"] = $"Không tìm thấy phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            return View(room);
        }

        // GET: Rooms/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.RoomTypeId = new SelectList(await _context.RoomTypes.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Rooms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Price,Area,IsAvailable,Description,RoomTypeId")] Room_BCS240030 room)
        {
            // Chức năng 6: RoomTypeId không tồn tại
            bool roomTypeExists = await _context.RoomTypes.AnyAsync(rt => rt.Id == room.RoomTypeId);
            if (!roomTypeExists)
            {
                ModelState.AddModelError(nameof(room.RoomTypeId), "Loại phòng không tồn tại.");
            }

            // Tên phòng không được trùng trong cùng loại phòng
            bool isDuplicate = await _context.Rooms.AnyAsync(r =>
                r.RoomTypeId == room.RoomTypeId && r.Name == room.Name);
            if (isDuplicate)
            {
                ModelState.AddModelError(nameof(room.Name), "Tên phòng đã tồn tại trong loại phòng này.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(room);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoomTypeId = new SelectList(await _context.RoomTypes.ToListAsync(), "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoomTypeId = new SelectList(await _context.RoomTypes.ToListAsync(), "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // POST: Rooms/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Name,Price,Area,IsAvailable,Description,RoomTypeId")] Room_BCS240030 room)
        {
            if (id != room.Id)
            {
                return NotFound();
            }

            bool roomTypeExists = await _context.RoomTypes.AnyAsync(rt => rt.Id == room.RoomTypeId);
            if (!roomTypeExists)
            {
                ModelState.AddModelError(nameof(room.RoomTypeId), "Loại phòng không tồn tại.");
            }

            bool isDuplicate = await _context.Rooms.AnyAsync(r =>
                r.RoomTypeId == room.RoomTypeId && r.Name == room.Name && r.Id != room.Id);
            if (isDuplicate)
            {
                ModelState.AddModelError(nameof(room.Name), "Tên phòng đã tồn tại trong loại phòng này.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(room);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Rooms.AnyAsync(e => e.Id == room.Id))
                    {
                        TempData["ErrorMessage"] = "Phòng này đã bị xóa bởi người khác.";
                        return RedirectToAction(nameof(Index));
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RoomTypeId = new SelectList(await _context.RoomTypes.ToListAsync(), "Id", "Name", room.RoomTypeId);
            return View(room);
        }

        // GET: Rooms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            return View(room);
            ViewBag.IsOccupied = !room.IsAvailable;

            return View(room);
        }

        // POST: Rooms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Phòng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            // Chặn xóa nếu phòng đang có người ở
            if (!room.IsAvailable)
            {
                TempData["ErrorMessage"] = "Không thể xóa phòng này vì đang có người ở.";
                return RedirectToAction(nameof(Index));
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ===== Chức năng 4: Quản lý ảnh =====

        // GET: Rooms/Images/5  (5 = RoomId)
        public async Task<IActionResult> Images(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .Include(r => r.RoomImages)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                TempData["ErrorMessage"] = $"Không tìm thấy phòng có Id = {id}.";
                return RedirectToAction(nameof(Index));
            }

            // Chức năng 6: phòng chưa có ảnh
            if (!room.RoomImages.Any())
            {
                ViewBag.NoImageMessage = "Phòng này chưa có ảnh nào.";
            }

            return View(room);
        }

        // POST: Rooms/AddImage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(int roomId, string imageUrl)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null)
            {
                TempData["ErrorMessage"] = "Phòng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                TempData["ErrorMessage"] = "Đường dẫn ảnh không được để trống.";
                return RedirectToAction(nameof(Images), new { id = roomId });
            }

            bool isFirstImage = !await _context.RoomImages.AnyAsync(ri => ri.RoomId == roomId);

            var image = new RoomImage_BCS240030
            {
                RoomId = roomId,
                ImageUrl = imageUrl,
                IsThumbnail = isFirstImage // ảnh đầu tiên tự động làm đại diện
            };

            _context.RoomImages.Add(image);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Images), new { id = roomId });
        }

        // POST: Rooms/SetThumbnail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetThumbnail(int imageId, int roomId)
        {
            // Chức năng 6: RoomImageId không tồn tại
            var targetImage = await _context.RoomImages.FindAsync(imageId);
            if (targetImage == null)
            {
                TempData["ErrorMessage"] = "Ảnh không tồn tại.";
                return RedirectToAction(nameof(Images), new { id = roomId });
            }

            // Mỗi phòng chỉ có tối đa 1 ảnh đại diện -> set tất cả về false trước
            var imagesOfRoom = await _context.RoomImages
                .Where(ri => ri.RoomId == roomId)
                .ToListAsync();

            foreach (var img in imagesOfRoom)
            {
                img.IsThumbnail = (img.Id == imageId);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Images), new { id = roomId });
        }

        // POST: Rooms/DeleteImage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int imageId, int roomId)
        {
            var image = await _context.RoomImages.FindAsync(imageId);
            if (image == null)
            {
                TempData["ErrorMessage"] = "Ảnh không tồn tại.";
            }
            else
            {
                _context.RoomImages.Remove(image);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Images), new { id = roomId });
        }
    }
}
