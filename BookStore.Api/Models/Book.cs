namespace BookStore.Api.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;
        
        public decimal Price { get; set; }

        // --- THÊM QUAN HỆ VỚI CATEGORY ---
        // 1. Foreign Key (Khóa ngoại thực sự trong SQL Server)
        public int? CategoryId { get; set; }
        // 2. Navigation Property (Cây cầu nối trong C#)
        public Category? Category { get; set; }

    }
}
