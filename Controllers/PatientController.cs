 using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Net;

namespace Api.Controllers;
[ApiController]
[Route("Api/Patient/")]
public class PatientController(IPatientService PatientService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Patient>> GetPatient()
    {
        return await PatientService.GetPatient();
    }

    [HttpPost]
    public async Task<Response<string>> AddPatientAsync(Patient Patient)
    {
        return await PatientService.AddPatientAsync(Patient);
    }

    [HttpGet("{PatientId}")]
    public async Task<Response<Patient>> GetPatientById(int PatientId)
    {
        return await PatientService.GetPatientById(PatientId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateAsync(Patient Patient)
    {
        return await PatientService.UpdateAsync(Patient);
    }
   [HttpPatch("{PatientId}")]
    public async Task<Response<string>> SoftDeleteAsync(int PatientId)
    {
        return await PatientService.SoftDelete(PatientId);
    }
}