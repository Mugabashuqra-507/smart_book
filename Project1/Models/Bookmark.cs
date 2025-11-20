using System;
using System.ComponentModel.DataAnnotations;

namespace Project1.Models
{
    public class Bookmark
    {
        public int BookmarkId { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual Book Book { get; set; }
    }
}