namespace BookStore.Api.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        // Navigation Property: 1 Thể loại có NHIỀU Cuốn sách
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
