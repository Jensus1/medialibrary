using MediaLibrary.Api.Data;
using MediaLibrary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MediaLibrary.Api.Endpoints;

public static class MediaItemEndpoints
{
    public static void MapMediaItemEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/media");

        group.MapGet("/", async (AppDbContext db) =>
        {
            var items = await db.MediaItems
                .Include(m => m.Genres)
                .OrderBy(m => m.Title)
                .ToListAsync();
            return items.Select(ToResponse);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.MediaItems.Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.Id == id);
            return item is null ? Results.NotFound() : Results.Ok(ToResponse(item));
        });

        group.MapPost("/", async (MediaItemRequest req, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                return Results.BadRequest("Title is required.");

            var item = new MediaItem
            {
                Title = req.Title.Trim(),
                Type = req.Type,
                Year = req.Year,
                Description = req.Description
            };
            await ApplyGenresAsync(item, req.Genres, db);

            db.MediaItems.Add(item);
            await db.SaveChangesAsync();
            return Results.Created($"/api/media/{item.Id}", ToResponse(item));
        });

        group.MapPut("/{id:int}", async (int id, MediaItemRequest req, AppDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                return Results.BadRequest("Title is required.");

            var item = await db.MediaItems.Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (item is null) return Results.NotFound();

            item.Title = req.Title.Trim();
            item.Type = req.Type;
            item.Year = req.Year;
            item.Description = req.Description;
            await ApplyGenresAsync(item, req.Genres, db);

            await db.SaveChangesAsync();
            return Results.Ok(ToResponse(item));
        });

        group.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.MediaItems.FindAsync(id);
            if (item is null) return Results.NotFound();

            db.MediaItems.Remove(item);
            await db.SaveChangesAsync();
            return Results.NoContent();
        });
    }

    private static MediaItemResponse ToResponse(MediaItem m) =>
        new(m.Id, m.Title, m.Type, m.Year, m.Description,
            m.Genres.Select(g => g.Name).OrderBy(n => n).ToList());

    private static async Task ApplyGenresAsync(
        MediaItem item, List<string>? names, AppDbContext db)
    {
        item.Genres.Clear();
        var cleaned = (names ?? [])
            .Select(n => n.Trim())
            .Where(n => n.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var name in cleaned)
        {
            var genre = await db.Genres.FirstOrDefaultAsync(g => g.Name == name)
                        ?? new Genre { Name = name };
            item.Genres.Add(genre);
        }
    }
}
