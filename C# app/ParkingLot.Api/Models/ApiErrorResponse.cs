namespace ParkingLot.Api.Models
{
    public class ApiErrorResponse
    {
        public required  string ErrorCode { get; set; }
        public required  string Message { get; set; }
    }
}
