using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShared.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Author { get; set; }
        public string? Description { get; set; }
        public List<Genre> Genres { get; set; } = new();
        public int? YearPublished { get; set; }
        [Required]
        public string Isbn { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string? CoverUrl { get; set; }
    }
}
