 using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/Schedule_slot/")]
public class Schedule_slotController(ISchedule_slotService Schedule_slotService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Schedule_slot>>  GetSchedule_slotAsync()
    {
        return await Schedule_slotService.GetSchedule_slotAsync();
    }

    [HttpPost]
    public async Task<Response<string>>  AddSchedule_slotAsync(Schedule_slot Schedule_slot)
    {
        return await Schedule_slotService. AddSchedule_slotAsync(Schedule_slot);
    }


    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Schedule_slot Schedule_slot)
    {
        return await Schedule_slotService.UpdateAsync(Schedule_slot);
    }
   [HttpPatch("{RoomId}")]
    public async Task<Response<string>> SoftDeleteAsync(int RoomId)
    {
        return await Schedule_slotService.SoftDelete(RoomId);
    }
}