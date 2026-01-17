 using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/Room/")]
public class RoomController(IRoomService RoomService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Room>> GetRoomAsync()
    {
        return await RoomService.GetRoomAsync();
    }

    [HttpPost]
    public async Task<Response<string>> AddRoomAsync(Room Room)
    {
        return await RoomService.AddRoomAsync(Room);
    }


    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Room Room)
    {
        return await RoomService.UpdateAsync(Room);
    }
   [HttpPatch("{RoomId}")]
    public async Task<Response<string>> SoftDeleteAsync(int RoomId)
    {
        return await RoomService.SoftDelete(RoomId);
    }
}