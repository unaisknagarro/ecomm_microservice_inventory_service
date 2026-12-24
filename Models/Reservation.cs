using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
public sealed class Reservation
{
    [BsonId, BsonRepresentation(BsonType.String)] public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string ProductId { get; set; } = "";
    public int Quantity { get; set; }
    public string OrderId { get; set; } = "";
    public bool Released { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
