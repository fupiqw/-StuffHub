using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace StuffHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly string _connectionString;

        public RoomsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = new List<object>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                string query = @"SELECT r.RoomID, r.RoomNumber, c.ClassName, f.FloorNumber, 
                                 r.Capacity, r.PricePerDay, r.Status 
                                 FROM Rooms r
                                 LEFT JOIN RoomClasses c ON r.ClassID = c.ClassID
                                 LEFT JOIN Floors f ON r.FloorID = f.FloorID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        rooms.Add(new
                        {
                            RoomId = reader["RoomID"],
                            RoomNumber = reader["RoomNumber"].ToString(),
                            Class = reader["ClassName"].ToString(),
                            Floor = reader["FloorNumber"] != DBNull.Value ? reader["FloorNumber"].ToString() : "-",
                            Capacity = Convert.ToInt32(reader["Capacity"]),
                            PricePerDay = Convert.ToDecimal(reader["PricePerDay"]),
                            Status = Convert.ToInt32(reader["Status"])
                        });
                    }
                }
            }

            return Ok(rooms);
        }
    }
}