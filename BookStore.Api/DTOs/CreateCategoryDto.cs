using System.ComponentModel.DataAnnotations;
namespace BookStore.Api.DTOs
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Tên thể loại là bắt buộc!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Tên thể loại phải từ 2 đến 50 ký tự!")]
        public string Name { get; set; } = string.Empty;
    }
}
