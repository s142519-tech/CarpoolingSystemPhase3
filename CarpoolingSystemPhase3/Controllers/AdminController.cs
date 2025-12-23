using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarpoolingSystemPhase3.Models;

namespace CarpoolingSystemPhase3.Controllers
{
    public class AdminController : Controller
    {
        private readonly CarpoolingDbContext _db;
        public AdminController(CarpoolingDbContext db) => _db = db;

        // 1) SEARCH users (READ)
        [HttpGet]
        public async Task<IActionResult> Users(string? keyword)
        {
            var q = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                q = q.Where(u => u.FullName.Contains(keyword) || u.Email.Contains(keyword));

            var results = await q.OrderBy(u => u.FullName).ToListAsync();
            return View(results);
        }

        // 2) ADD user (INSERT) - GET
        [HttpGet]
        public IActionResult CreateUser() => View();

        // 2) ADD user (INSERT) - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(User user)
        {
            if (!ModelState.IsValid) return View(user);

            
            user.CreatedAt = DateTime.Now;

            _db.Users.Add(user); // INSERT
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Users));
        }

        // 3) UPDATE user - GET
        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // 3) UPDATE user - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(int id, User user)
        {
            if (id != user.UserId) return BadRequest();
            if (!ModelState.IsValid) return View(user);

            _db.Users.Update(user); // UPDATE
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Users));
        }

        // 4) DELETE user - GET
        [HttpGet]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // 4) DELETE user - POST
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();

            _db.Users.Remove(user); // DELETE
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Users));
        }
    }
}

