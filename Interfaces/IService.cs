using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
namespace InventoryService;
public interface IService {
 IResult Health();
 Task<IResult> GetApiInventoryProductid2(string productId);
 Task<IResult> PutApiInventoryProductid3(string productId, StockInput input);
 Task<IResult> PostApiInventoryReservations4(ReserveRequest input);
 Task<IResult> PostApiInventoryReservationsReservationidRelease5(string reservationId);
}
