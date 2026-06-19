using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KTGK.Models
{
    public class Room_BCS240030
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên phòng không được để trống")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Diện tích phải lớn hơn 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Area { get; set; }

        public bool IsAvailable { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại phòng")]
        public int RoomTypeId { get; set; }

        public RoomType_BCS240030? RoomType { get; set; }

        // 1 Room có nhiều RoomImage
        public ICollection<RoomImage_BCS240030> RoomImages { get; set; } = new List<RoomImage_BCS240030>();

        // Thuộc tính tính toán, KHÔNG map vào database
        [NotMapped]
        public decimal PricePerSquareMeter => Area > 0 ? Price / Area : 0;
    }
}
