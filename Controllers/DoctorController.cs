 using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/Doctor/")]
public class DoctorController(IDoctorService DoctorService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Doctor>> GetDoctorAsync()
    {
        return await DoctorService.GetDoctorAsync();
    }

    [HttpPost]
    public async Task<Response<string>> AddDoctorAsync(Doctor Doctor)
    {
        return await DoctorService.AddDoctorAsync(Doctor);
    }

    [HttpGet("{DoctorId}")]
    public async Task<Response<Doctor>> GetDoctorById(int DoctorId)
    {
        return await DoctorService.GetDoctorById(DoctorId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Doctor Doctor)
    {
        return await DoctorService.UpdateAsync(Doctor);
    }
   [HttpPatch("{DoctorId}")]
    public async Task<Response<string>> SoftDeleteAsync(int DoctorId)
    {
        return await DoctorService.SoftDelete(DoctorId);
    }
}