using System.Text.Json.Serialization;

namespace BookAPI.OpenLibrary
{
    public class OpenLibraryBook
    {
        public string Title { get; set; } = "";

        [JsonPropertyName("author_name")]
        public List<string>? AuthorNames { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("isbn")]
        public List<string>? Isbns { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }
    }

    public class OpenLibraryResponse
    {
        public List<OpenLibraryBook> Docs { get; set; } = new();
    }
}
