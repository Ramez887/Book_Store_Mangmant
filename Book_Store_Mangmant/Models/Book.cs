using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Book_Store_Mangmant.Models
{
    public class Book
    {
            public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required")]
        [StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;
        [Precision(18, 2)]
        [Range(typeof(decimal), "0.01", "1000000",
    ErrorMessage = "Price must be between 0.01 and 1000000")]
        public decimal Price { get; set; }

        [Range(0, 100000,
            ErrorMessage = "Quantity must be between 0 and 100000")]
        public int Quantity { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Please select an author")]
        [Display(Name = "Author")]
        public int AuthorId { get; set; }

            public Author? Author { get; set; }

            public bool IsDeleted { get; set; } = false;
        }
    }

