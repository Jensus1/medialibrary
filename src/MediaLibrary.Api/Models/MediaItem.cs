namespace MediaLibrary.Api.Models;

public class MediaItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public MediaType Type { get; set; }
    public int? Year { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Genre> Genres { get; set; } = [];
}
