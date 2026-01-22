using Microsoft.AspNetCore.Mvc;
using Moq;
using ParkingLot.Api.Controllers;
using ParkingLot.Api.Models;
using ParkingLotSystem.Dtos;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Services.Interfaces;
using Xunit;
using ParkingLotSystem.Domain.Models;

namespace ParkingLot.Api.Tests.Controllers
{
    public class AdminControllerTests
    {
        private readonly Mock<IAdminService> _adminServiceMock;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            _adminServiceMock = new Mock<IAdminService>();
            _controller = new AdminController(_adminServiceMock.Object);
        }

        [Fact]
        public void GetParkingFloorDetails_ShouldReturnOk()
        {
            var data = new List<FloorDetailsDto>
            {
                new FloorDetailsDto
                {
                    FloorNumber = 1,
                    Capacity = 50,
                    AllowedVehicleTypes = new List<VehicleType>
                    {
                        VehicleType.TwoWheeler
                    }
                }
            };

            _adminServiceMock
                .Setup(s => s.GetFloorDetails())
                .Returns(data);

            var result = _controller.GetParkingFloorDetails();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<IReadOnlyCollection<FloorDetailsDto>>(ok.Value);
        }

        [Fact]
        public void GetActiveVehicles_ShouldReturnOk()
        {
            var tickets = new List<ParkingTicket>
            {
                new ParkingTicket("KA01AB1234", VehicleType.FourWheeler, 2, 5)
            };

            _adminServiceMock
                .Setup(s => s.GetActiveVehicles())
                .Returns(tickets);

            var result = _controller.GetActiveVehicles();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<IReadOnlyCollection<ParkingTicket>>(ok.Value);
        }

        [Fact]
        public void GetParkingHistory_ShouldReturnOk()
        {
            var tickets = new List<ParkingTicket>
            {
                new ParkingTicket("KA01AB9999", VehicleType.FourWheeler, 3, 8)
            };

            _adminServiceMock
                .Setup(s => s.GetParkingHistory())
                .Returns(tickets);

            var result = _controller.GetParkingHistory();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<IReadOnlyCollection<ParkingTicket>>(ok.Value);
        }

        [Fact]
        public void GetCurrentParkingFloorStatus_ShouldReturnOk()
        {
            var status = new List<ParkingFloorStatusDto>
            {
                new ParkingFloorStatusDto
                {
                    FloorNumber = 1,
                    Capacity = 50,
                    OccupiedSlots = 20,
                    EmptySlots = 30,
                    AllowedVehicleTypes = new List<VehicleType>
                    {
                        VehicleType.TwoWheeler
                    }
                }
            };

            _adminServiceMock
                .Setup(s => s.GetCurrentParkingFloorStatus())
                .Returns(status);

            var result = _controller.GetCurrentParkingFloorStatus();

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.IsAssignableFrom<IReadOnlyCollection<ParkingFloorStatusDto>>(ok.Value);
        }

        [Fact]
        public void AddFloor_ShouldReturnOk_WhenValidRequest()
        {
            var request = new AddFloorRequest
            {
                FloorNumber = 4,
                Capacity = 30,
                AllowedVehicleTypes = new List<VehicleType>
                {
                    VehicleType.FourWheeler
                }
            };

            var result = _controller.AddFloor(request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public void UpdateFloorCapacity_ShouldReturnOk_WhenFloorExists()
        {
            var request = new UpdateCapacityRequest
            {
                NewCapacity = 40
            };

            var result = _controller.UpdateFloorCapacity(1, request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public void UpdateAllowedVehicleTypes_ShouldReturnOk_WhenFloorExists()
        {
            var request = new UpdateVehicleTypesRequest
            {
                AllowedVehicleTypes = new List<VehicleType>
                {
                    VehicleType.TwoWheeler,
                    VehicleType.FourWheeler
                }
            };

            var result = _controller.UpdateAllowedVehicleTypes(1, request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public void UpdateFloorConfiguration_ShouldReturnOk_WhenFloorExists()
        {
            var request = new FloorConfigUpdateRequest
            {
                NewCapacity = 60,
                AllowedVehicleTypes = new List<VehicleType>
                {
                    VehicleType.FourWheeler
                }
            };

            var result = _controller.UpdateFloorConfiguration(1, request);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        // 🔥 UPDATED FAILURE TESTS (EXCEPTION-BASED)

        [Fact]
        public void AddFloor_ShouldThrowArgumentException_WhenInvalidInput()
        {
            var request = new AddFloorRequest
            {
                FloorNumber = -1,
                Capacity = -10
            };

            _adminServiceMock
                .Setup(s => s.AddFloor(
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<VehicleType>>()))
                .Throws(new ArgumentException("Invalid floor configuration"));

            Assert.Throws<ArgumentException>(() => _controller.AddFloor(request));
        }

        [Fact]
        public void UpdateFloorCapacity_ShouldThrowKeyNotFoundException_WhenFloorDoesNotExist()
        {
            _adminServiceMock
                .Setup(s => s.UpdateFloorCapacity(99, It.IsAny<int>()))
                .Throws(new KeyNotFoundException("Floor not found"));

            Assert.Throws<KeyNotFoundException>(() =>
                _controller.UpdateFloorCapacity(
                    99,
                    new UpdateCapacityRequest { NewCapacity = 10 }));
        }

        [Fact]
        public void UpdateAllowedVehicleTypes_ShouldThrowKeyNotFoundException_WhenFloorDoesNotExist()
        {
            _adminServiceMock
                .Setup(s => s.UpdateAllowedVehicleTypes(
                    99,
                    It.IsAny<List<VehicleType>>()))
                .Throws(new KeyNotFoundException("Floor not found"));

            Assert.Throws<KeyNotFoundException>(() =>
                _controller.UpdateAllowedVehicleTypes(
                    99,
                    new UpdateVehicleTypesRequest()));
        }
    }
}
