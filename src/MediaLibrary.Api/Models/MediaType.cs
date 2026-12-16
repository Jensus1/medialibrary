using System.Text.Json.Serialization;

namespace MediaLibrary.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MediaType { Book, Movie }
