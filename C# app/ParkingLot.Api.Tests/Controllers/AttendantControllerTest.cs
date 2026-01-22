using Microsoft.AspNetCore.Mvc;
using Moq;
using ParkingLot.Api.Controllers;
using ParkingLot.Api.Models;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Dtos;
using ParkingLotSystem.Services.Interfaces;
using Xunit;

namespace ParkingLot.Api.Tests.Controllers
{
    public class AttendantControllerTests
    {
        private readonly Mock<IAttendantService> _serviceMock;
        private readonly AttendantController _controller;

        public AttendantControllerTests()
        {
            _serviceMock = new Mock<IAttendantService>();
            _controller = new AttendantController(_serviceMock.Object);
        }

        [Fact]
        public void ParkVehicle_ShouldReturnOk_WhenRequestIsValid()
        {
            var request = new ParkVehicleRequest
            {
                VehicleNumber = "KA01AB1234",
                VehicleType = VehicleType.FourWheeler
            };

            var ticket = new ParkingTicket(
                request.VehicleNumber,
                request.VehicleType,
                2, 5);

            _serviceMock
                .Setup(s => s.ParkVehicle(request.VehicleNumber, request.VehicleType))
                .Returns(ticket);

            var result = _controller.ParkVehicle(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(ticket, okResult.Value);
        }

        [Fact]
        public void ExitVehicle_ShouldReturnOk_WhenVehicleExists()
        {
            var ticket = new ParkingTicket(
                "KA01AB1234",
                VehicleType.FourWheeler,
                2, 5);

            ticket.CloseTicket();

            _serviceMock
                .Setup(s => s.RemoveVehicle("KA01AB1234"))
                .Returns(ticket);

            var result = _controller.ExitVehicle("KA01AB1234");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedTicket = Assert.IsType<ParkingTicket>(okResult.Value);

            Assert.NotNull(returnedTicket.OutTime);
        }

        [Fact]
        public void GetAvailability_ShouldReturnOk_WithFloorAvailabilityData()
        {
            var availability = new List<FloorAvailabilityDto>
            {
                new FloorAvailabilityDto
                {
                    FloorNumber = 1,
                    TotalCapacity = 50,
                    AllowedVehicleTypes = new List<VehicleType>
                    {
                        VehicleType.TwoWheeler
                    },
                    AvailableSlotsCount = 20,
                    AvailableSlots = new List<int> { 1, 2, 3, 4, 5 }
                },
                new FloorAvailabilityDto
                {
                    FloorNumber = 2,
                    TotalCapacity = 25,
                    AllowedVehicleTypes = new List<VehicleType>
                    {
                        VehicleType.FourWheeler
                    },
                    AvailableSlotsCount = 10,
                    AvailableSlots = new List<int> { 6, 7, 8 }
                }
            };

            _serviceMock
                .Setup(s => s.GetAvailability())
                .Returns(availability);

            var result = _controller.GetAvailability();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response =
                Assert.IsAssignableFrom<IReadOnlyCollection<FloorAvailabilityDto>>(okResult.Value);

            Assert.Equal(2, response.Count);
        }

        // 🔥 UPDATED FAILURE TESTS (EXCEPTION-BASED)

        [Fact]
        public void ParkVehicle_ShouldThrowArgumentException_WhenInputIsInvalid()
        {
            var request = new ParkVehicleRequest
            {
                VehicleNumber = "",
                VehicleType = VehicleType.FourWheeler
            };

            _serviceMock
                .Setup(s => s.ParkVehicle(It.IsAny<string>(), It.IsAny<VehicleType>()))
                .Throws(new ArgumentException("Invalid vehicle number"));

            Assert.Throws<ArgumentException>(() =>
                _controller.ParkVehicle(request));
        }

        [Fact]
        public void ParkVehicle_ShouldThrowInvalidOperationException_WhenDuplicateVehicle()
        {
            var request = new ParkVehicleRequest
            {
                VehicleNumber = "KA01AB1234",
                VehicleType = VehicleType.FourWheeler
            };

            _serviceMock
                .Setup(s => s.ParkVehicle(request.VehicleNumber, request.VehicleType))
                .Throws(new InvalidOperationException("Vehicle already parked"));

            Assert.Throws<InvalidOperationException>(() =>
                _controller.ParkVehicle(request));
        }

        [Fact]
        public void ExitVehicle_ShouldThrowKeyNotFoundException_WhenVehicleDoesNotExist()
        {
            _serviceMock
                .Setup(s => s.RemoveVehicle("KA01AB9999"))
                .Throws(new KeyNotFoundException("Vehicle not found"));

            Assert.Throws<KeyNotFoundException>(() =>
                _controller.ExitVehicle("KA01AB9999"));
        }
    }
}
