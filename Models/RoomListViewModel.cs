using Microsoft.AspNetCore.Mvc.Rendering;

namespace KTGK.Models
{
    public class RoomListViewModel
    {
        public List<Room_BCS240030> Rooms { get; set; } = new();
        public List<SelectListItem> RoomTypeOptions { get; set; } = new();

        // Các điều kiện lọc - giữ lại sau khi search nhờ binding 2 chiều trên form GET
        public string? SearchName { get; set; }
        public int? RoomTypeId { get; set; }
        public bool? IsAvailable { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortOrder { get; set; } // "price_asc" | "price_desc" | "area_desc"
    }
}
