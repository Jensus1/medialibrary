namespace MediaLibrary.Api.Models;

public record MediaItemRequest(
    string Title,
    MediaType Type,
    int? Year,
    string? Description,
    List<string>? Genres);

public record MediaItemResponse(
    int Id,
    string Title,
    MediaType Type,
    int? Year,
    string? Description,
    List<string> Genres);
