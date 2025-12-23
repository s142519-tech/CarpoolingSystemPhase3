using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarpoolingSystemPhase3.Models;

namespace CarpoolingSystemPhase3.Controllers.Api
{
    [Route("api/users")]
    [ApiController]
    public class UsersApiController : ControllerBase
    {
        private readonly CarpoolingDbContext _db;
        public UsersApiController(CarpoolingDbContext db) => _db = db;

        // READ + SEARCH: GET api/users?keyword=ali
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string? keyword)
        {
            var q = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                q = q.Where(u => u.FullName.Contains(keyword) || u.Email.Contains(keyword));

            var results = await q.OrderBy(u => u.FullName).ToListAsync();
            return Ok(results);
        }

        // READ by id: GET api/users/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        // ADD: POST api/users
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            user.CreatedAt = DateTime.Now;

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserId }, user);
        }

        // UPDATE: PUT api/users/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            if (id != user.UserId) return BadRequest("Route id does not match body UserId.");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var exists = await _db.Users.AnyAsync(u => u.UserId == id);
            if (!exists) return NotFound();

            _db.Users.Update(user);
            await _db.SaveChangesAsync();

            return Ok(user);
        }

        // DELETE: DELETE api/users/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User deleted", id });
        }
    }
}
