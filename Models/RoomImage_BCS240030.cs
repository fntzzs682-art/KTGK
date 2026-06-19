using System.ComponentModel.DataAnnotations;

namespace KTGK.Models
{
    public class RoomImage_BCS240030
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Đường dẫn ảnh không được để trống")]
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsThumbnail { get; set; }

        [Required]
        public int RoomId { get; set; }

        public Room_BCS240030? Room { get; set; }
    }
}
