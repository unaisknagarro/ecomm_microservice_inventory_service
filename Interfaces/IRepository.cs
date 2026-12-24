using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
public interface IRepository {
 IMongoCollection<Stock> stock { get; }
 IMongoCollection<Reservation> reservations { get; }
}

