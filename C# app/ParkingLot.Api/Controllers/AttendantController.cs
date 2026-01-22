using Microsoft.AspNetCore.Mvc;
using ParkingLot.Api.Models;
using ParkingLotSystem.Services.Interfaces;


[ApiController]
[Route("api/attendant")]
public class AttendantController : ControllerBase
{
    private readonly IAttendantService _attendantService;

    public AttendantController(IAttendantService attendantService)
    {
        _attendantService = attendantService;
    }

    [HttpPost("park")]
    public IActionResult ParkVehicle([FromBody] ParkVehicleRequest request)
    {
        var ticket = _attendantService.ParkVehicle(
            request.VehicleNumber,
            request.VehicleType
        );

        return Ok(ticket);
    }

    [HttpPost("exit/{vehicleNumber}")]
    public IActionResult ExitVehicle(string vehicleNumber)
    {
        var ticket = _attendantService.RemoveVehicle(vehicleNumber);
        return Ok(ticket);
    }

    [HttpGet("availability")]
    public IActionResult GetAvailability()
    {
        return Ok(_attendantService.GetAvailability());
    }
}
