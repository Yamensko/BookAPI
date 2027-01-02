using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShared.Models
{
    public class BookSearchResult
    {
        public string Title { get; set; } = "";
        public string? Author { get; set; }
        public string? Isbn { get; set; }
        public int? Year { get; set; }
        public string? CoverUrl { get; set; }
        public bool InLibrary { get; set; }
    }
}
