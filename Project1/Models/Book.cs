using System;
using System.ComponentModel.DataAnnotations;

namespace Project1.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100)]
        public string Author { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string Content { get; set; }

        [StringLength(200)]
        public string CoverImageUrl { get; set; }

        public string Category { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public bool IsBookmarked { get; set; }
    }
}