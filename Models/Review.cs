using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TP2.Models;

public class Review
{
    [BsonId]
    public ObjectId Id { get; set; }

    public int MovieId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();
}