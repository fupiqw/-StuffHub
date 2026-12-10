using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace StuffHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly string? _connectionString;

        public BookingsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public class BookingRequest
        {
            public int RoomId { get; set; }
            public int ClientId { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
        {
            if (request.CheckOutDate <= request.CheckInDate)
                return BadRequest("Дата выезда должна быть позже даты заезда");

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string checkQuery = @"SELECT COUNT(*) FROM Bookings 
                                      WHERE RoomID = @roomId AND Status NOT IN (2, 3) 
                                      AND CheckInDate < @checkOut AND CheckOutDate > @checkIn";

                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@roomId", request.RoomId);
                    checkCmd.Parameters.AddWithValue("@checkIn", request.CheckInDate);
                    checkCmd.Parameters.AddWithValue("@checkOut", request.CheckOutDate);

                    int count = Convert.ToInt32(await checkCmd.ExecuteScalarAsync());
                    if (count > 0)
                    {
                        return Conflict(new { error = "Номер уже занят на выбранные даты" });
                    }
                }

                string insertQuery = @"INSERT INTO Bookings (RoomID, ClientID, CheckInDate, CheckOutDate, Status) 
                                       OUTPUT INSERTED.BookingID 
                                       VALUES (@roomId, @clientId, @checkIn, @checkOut, 0)";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@roomId", request.RoomId);
                    insertCmd.Parameters.AddWithValue("@clientId", request.ClientId);
                    insertCmd.Parameters.AddWithValue("@checkIn", request.CheckInDate);
                    insertCmd.Parameters.AddWithValue("@checkOut", request.CheckOutDate);

                    int newBookingId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());

                    return StatusCode(201, new { bookingId = newBookingId, message = "Бронь успешно создана" });
                }
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingStatus(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                string query = @"SELECT b.BookingID, r.RoomNumber, c.FullName, b.CheckInDate, b.CheckOutDate, b.Status 
                                 FROM Bookings b
                                 JOIN Rooms r ON b.RoomID = r.RoomID
                                 JOIN Clients c ON b.ClientID = c.ClientID
                                 WHERE b.BookingID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            var booking = new
                            {
                                BookingId = reader["BookingID"],
                                RoomNumber = reader["RoomNumber"].ToString(),
                                ClientName = reader["FullName"].ToString(),
                                CheckInDate = Convert.ToDateTime(reader["CheckInDate"]).ToString("yyyy-MM-dd"),
                                CheckOutDate = Convert.ToDateTime(reader["CheckOutDate"]).ToString("yyyy-MM-dd"),
                                Status = Convert.ToInt32(reader["Status"])
                            };
                            return Ok(booking);
                        }
                        else
                        {
                            return NotFound("Бронь не найдена");
                        }
                    }
                }
            }
        }
    }
}