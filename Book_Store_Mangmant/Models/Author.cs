using System.ComponentModel.DataAnnotations;

namespace Book_Store_Mangmant.Models
{
    public class Author
    {
      public int Id { get; set; }
        [Required(ErrorMessage = "Author name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        [StringLength(50, MinimumLength = 2)]
        public string Country { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new List<Book>();
    }
}
