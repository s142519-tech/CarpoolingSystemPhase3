using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarpoolingSystemPhase3.Models;

namespace CarpoolingSystemPhase3.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerApiController : ControllerBase
    {
        private readonly CarpoolingDbContext _db;
        public PassengerApiController(CarpoolingDbContext db) => _db = db;

        // SEARCH RIDES: GET api/passenger/rides?from=A&to=B&date=2025-12-24
        [HttpGet("rides")]
        public async Task<IActionResult> SearchRides([FromQuery] string? from, [FromQuery] string? to, [FromQuery] DateOnly? date)
        {
            var q = _db.Rides.AsQueryable();

            if (!string.IsNullOrWhiteSpace(from))
                q = q.Where(r => r.FromLocation.Contains(from));

            if (!string.IsNullOrWhiteSpace(to))
                q = q.Where(r => r.ToLocation.Contains(to));

            if (date.HasValue)
                q = q.Where(r => r.RideDate == date.Value);

            var results = await q
                .OrderBy(r => r.RideDate)
                .ThenBy(r => r.RideTime)
                .ToListAsync();

            return Ok(results);
        }

        // READ REQUESTS for passenger: GET api/passenger/requests?passengerId=1
        [HttpGet("requests")]
        public async Task<IActionResult> GetMyRequests([FromQuery] int passengerId)
        {
            var reqs = await _db.RideRequests
                .Where(rq => rq.PassengerId == passengerId)
                .OrderBy(rq => rq.RequestId)
                .ToListAsync();

            return Ok(reqs);
        }

        // ADD REQUEST: POST api/passenger/requests
        [HttpPost("requests")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateRideRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            //  checks 
            var rideExists = await _db.Rides.AnyAsync(r => r.RideId == dto.RideId);
            if (!rideExists) return NotFound("Ride not found.");

            var passengerExists = await _db.Users.AnyAsync(u => u.UserId == dto.PassengerId);
            if (!passengerExists) return NotFound("Passenger not found.");

            var req = new RideRequest
            {
                RideId = dto.RideId,
                PassengerId = dto.PassengerId,
                Status = "Pending"
            };

            _db.RideRequests.Add(req);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRequestById), new { id = req.RequestId }, req);
        }

        // READ REQUEST by id: GET api/passenger/requests/10
        [HttpGet("requests/{id:int}")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var req = await _db.RideRequests.FindAsync(id);
            return req == null ? NotFound() : Ok(req);
        }

        // UPDATE REQUEST: PUT api/passenger/requests/10
        [HttpPut("requests/{id:int}")]
        public async Task<IActionResult> UpdateRequest(int id, [FromBody] RideRequest req)
        {
            if (id != req.RequestId) return BadRequest("Route id does not match body RequestId.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exists = await _db.RideRequests.AnyAsync(r => r.RequestId == id);
            if (!exists) return NotFound();

            _db.RideRequests.Update(req);
            await _db.SaveChangesAsync();

            return Ok(req);
        }

        // DELETE REQUEST: DELETE api/passenger/requests/10
        [HttpDelete("requests/{id:int}")]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var req = await _db.RideRequests.FindAsync(id);
            if (req == null) return NotFound();

            _db.RideRequests.Remove(req);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Request deleted", id });
        }
    }

    //  DTO for creating a request
    public class CreateRideRequestDto
    {
        public int RideId { get; set; }
        public int PassengerId { get; set; }
    }
}
