namespace MediaLibrary.Api.Models;

public class Genre
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<MediaItem> MediaItems { get; set; } = [];
}
