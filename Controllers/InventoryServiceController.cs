using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
[ApiController]
public sealed class InventoryServiceController(IService service) : ControllerBase {
 [HttpGet("/health")]
 public IResult Health() => service.Health();
 [HttpGet("/api/inventory/{productId}")]
 public Task<IResult> GetApiInventoryProductid2(string productId) => service.GetApiInventoryProductid2(productId);
 [HttpPut("/api/inventory/{productId}")]
 public Task<IResult> PutApiInventoryProductid3(string productId, StockInput input) => service.PutApiInventoryProductid3(productId, input);
 [HttpPost("/api/inventory/reservations")]
 public Task<IResult> PostApiInventoryReservations4(ReserveRequest input) => service.PostApiInventoryReservations4(input);
 [HttpPost("/api/inventory/reservations/{reservationId}/release")]
 public Task<IResult> PostApiInventoryReservationsReservationidRelease5(string reservationId) => service.PostApiInventoryReservationsReservationidRelease5(reservationId);
}
