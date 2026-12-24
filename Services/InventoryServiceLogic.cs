using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
public sealed class InventoryServiceLogic(IRepository repository) : IService {
 private IMongoCollection<Stock> stock => repository.stock;
 private IMongoCollection<Reservation> reservations => repository.reservations;
 public IResult Health() => Results.Ok(new { service = "inventory", status = "healthy" });
 public async Task<IResult> GetApiInventoryProductid2(string productId) {
    var item = await stock.Find(x => x.ProductId == productId).FirstOrDefaultAsync();
    return item is null ? Results.NotFound() : Results.Ok(item);
}
 public async Task<IResult> PutApiInventoryProductid3(string productId, StockInput input) {
    if (input.Quantity < 0) return Results.BadRequest("Quantity cannot be negative.");
    await stock.UpdateOneAsync(x => x.ProductId == productId,
        Builders<Stock>.Update.Set(x => x.Quantity, input.Quantity).Set(x => x.UpdatedAtUtc, DateTime.UtcNow),
        new UpdateOptions { IsUpsert = true });
    return Results.Ok(await stock.Find(x => x.ProductId == productId).FirstAsync());
}
 public async Task<IResult> PostApiInventoryReservations4(ReserveRequest input) {
    if (input.Quantity <= 0) return Results.BadRequest("Quantity must be positive.");
    // Atomic conditional decrement prevents overselling for a single product.
    var updated = await stock.FindOneAndUpdateAsync(
        x => x.ProductId == input.ProductId && x.Quantity >= input.Quantity,
        Builders<Stock>.Update.Inc(x => x.Quantity, -input.Quantity).Set(x => x.UpdatedAtUtc, DateTime.UtcNow),
        new FindOneAndUpdateOptions<Stock> { ReturnDocument = ReturnDocument.After });
    if (updated is null) return Results.Conflict("Insufficient stock or product not found.");
    var reservation = new Reservation { ProductId = input.ProductId, Quantity = input.Quantity, OrderId = input.OrderId };
    await reservations.InsertOneAsync(reservation);
    return Results.Ok(reservation);
}
 public async Task<IResult> PostApiInventoryReservationsReservationidRelease5(string reservationId) {
    var reservation = await reservations.Find(x => x.Id == reservationId && !x.Released).FirstOrDefaultAsync();
    if (reservation is null) return Results.NotFound("Reservation not found or already released.");
    var changed = await reservations.UpdateOneAsync(x => x.Id == reservationId && !x.Released,
        Builders<Reservation>.Update.Set(x => x.Released, true));
    if (changed.ModifiedCount == 0) return Results.Conflict("Reservation already released.");
    await stock.UpdateOneAsync(x => x.ProductId == reservation.ProductId,
        Builders<Stock>.Update.Inc(x => x.Quantity, reservation.Quantity).Set(x => x.UpdatedAtUtc, DateTime.UtcNow));
    return Results.Ok(new { released = true });
}
}
