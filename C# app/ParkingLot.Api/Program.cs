using ParkingLot.Api.Infra;
using ParkingLotSystem.Domain.Enums;
using ParkingLotSystem.Domain.Models;
using ParkingLotSystem.Services.Interfaces;
using ParkingLotSystem.Services.Implementations;
using ParkingLot.Api.Middleware;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// Dependency Injection
builder.Services.AddSingleton<IActiveVehicleRegistry, ActiveVehicleRegistry>();
builder.Services.AddSingleton<ITicketService, TicketService>();

builder.Services.AddSingleton(provider =>
{
    var parkingLot = new ParkingLotSystem.Domain.Models.ParkingLot();

    parkingLot.AddFloor(
        new ParkingFloor(0, 50, new[] { VehicleType.TwoWheeler }),
        new[] { VehicleType.TwoWheeler });

    parkingLot.AddFloor(
        new ParkingFloor(1, 40, new[] { VehicleType.FourWheeler }),
        new[] { VehicleType.TwoWheeler, VehicleType.FourWheeler });

    parkingLot.AddFloor(
        new ParkingFloor(2, 30, new[] { VehicleType.FourWheeler }),
        new[] { VehicleType.FourWheeler });
    parkingLot.AddFloor(
        new ParkingFloor(3, 30, new[] { VehicleType.FourWheeler }),
        new[] { VehicleType.FourWheeler });

    return parkingLot;
});

builder.Services.AddSingleton<IParkingService, ParkingService>();
builder.Services.AddSingleton<IAttendantService, AttendantService>();
builder.Services.AddSingleton<IAdminService, AdminService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var attendantService = scope.ServiceProvider.GetRequiredService<IAttendantService>();
    SeedData.SeedInitialTickets(attendantService);
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();                 
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers();
app.Run();
