using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
public sealed class MongoRepository(MongoContext context) : IRepository {
 public IMongoCollection<Stock> stock => context.Database.GetCollection<Stock>("Stock");
 public IMongoCollection<Reservation> reservations => context.Database.GetCollection<Reservation>("Reservations");
}
