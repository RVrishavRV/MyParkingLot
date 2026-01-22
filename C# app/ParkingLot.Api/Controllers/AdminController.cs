using Microsoft.AspNetCore.Mvc;
using ParkingLotSystem.Services.Interfaces;
using ParkingLot.Api.Models;


namespace ParkingLot.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("floorDetails")]
        public IActionResult GetParkingFloorDetails()
        {
            return Ok(_adminService.GetFloorDetails());
        }

        [HttpGet("active")]
        public IActionResult GetActiveVehicles()
        {
            return Ok(_adminService.GetActiveVehicles());
        }

        [HttpGet("history")]
        public IActionResult GetParkingHistory()
        {
            return Ok(_adminService.GetParkingHistory());
        }

        [HttpPost("addFloors")]
        public IActionResult AddFloor([FromBody] AddFloorRequest request)
        {
            _adminService.AddFloor(
                request.FloorNumber,
                request.Capacity,
                request.AllowedVehicleTypes);

            return Ok(new { message = "Floor added successfully." });
        }

        [HttpPut("updateFloors/capacity/{floorNumber}")]
        public IActionResult UpdateFloorCapacity(
            int floorNumber,
            [FromBody] UpdateCapacityRequest request)
        {
            _adminService.UpdateFloorCapacity(
                floorNumber,
                request.NewCapacity);

            return Ok(new { message = "Floor capacity updated successfully." });
        }

        [HttpPut("updateFloorVehicleType/{floorNumber}")]
        public IActionResult UpdateAllowedVehicleTypes(
            int floorNumber,
            [FromBody] UpdateVehicleTypesRequest request)
        {
            _adminService.UpdateAllowedVehicleTypes(
                floorNumber,
                request.AllowedVehicleTypes);

            return Ok(new { message = "Allowed vehicle types updated successfully." });
        }

        [HttpGet("currentParkingFloorStatus")]
        public IActionResult GetCurrentParkingFloorStatus()
        {
            return Ok(_adminService.GetCurrentParkingFloorStatus());
        }

        [HttpPut("floorConfigUpdate/{floorNumber}")]
        public IActionResult UpdateFloorConfiguration(
            int floorNumber,
            [FromBody] FloorConfigUpdateRequest request)
        {
            _adminService.UpdateFloorConfiguration(
                floorNumber,
                request.NewCapacity,
                request.AllowedVehicleTypes);

            return Ok(new { message = "Floor configuration updated successfully." });
        }
    }
}
