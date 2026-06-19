using System.ComponentModel.DataAnnotations;

namespace KTGK.Models
{
    public class RoomType_BCS240030
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên loại phòng không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // 1 RoomType có nhiều Room
        public ICollection<Room_BCS240030> Rooms { get; set; } = new List<Room_BCS240030>();
    }
}
