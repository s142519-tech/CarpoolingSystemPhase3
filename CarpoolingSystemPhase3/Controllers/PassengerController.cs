using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarpoolingSystemPhase3.Models;
using CarpoolingSystemPhase3.ViewModels;

namespace CarpoolingSystemPhase3.Controllers
{
    public class PassengerController : Controller
    {
        private readonly CarpoolingDbContext _db;
        public PassengerController(CarpoolingDbContext db) => _db = db;

        // 1) SEARCH rides (READ)
        [HttpGet]
        public async Task<IActionResult> Search(string? from, string? to, DateOnly? date)

        {
            var vm = new RideSearchVM
            {
                FromLocation = from,
                ToLocation = to,
                RideDate = date
            };

            var q = _db.Rides.AsQueryable();

            if (!string.IsNullOrWhiteSpace(from))
                q = q.Where(r => r.FromLocation.Contains(from));

            if (!string.IsNullOrWhiteSpace(to))
                q = q.Where(r => r.ToLocation.Contains(to));

            if (date.HasValue)
                q = q.Where(r => r.RideDate == date.Value);


            vm.Results = await q
                .OrderBy(r => r.RideDate)
                .ThenBy(r => r.RideTime)
                .ToListAsync();

            return View(vm);
        }

        // GET
        [HttpGet]
        public IActionResult CreateRequest(int rideId, int passengerId)
        {
            ViewBag.RideId = rideId;
            ViewBag.PassengerId = passengerId;
            return View();
        }

        // POST
        [HttpPost, ActionName("CreateRequest")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequestPost(int rideId, int passengerId)
        {
            var req = new RideRequest   
            {
                RideId = rideId,
                PassengerId = passengerId,
                Status = "Pending"
            };

            _db.RideRequests.Add(req);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests), new { passengerId });
        }



        
        [HttpGet]
        public async Task<IActionResult> MyRequests(int passengerId)
        {
            var reqs = await _db.RideRequests
                .Where(rq => rq.PassengerId == passengerId)
                .OrderBy(rq => rq.RequestId)
                .ToListAsync();

            return View(reqs);
        }

        // 3) UPDATE request - GET
        [HttpGet]
        public async Task<IActionResult> EditRequest(int id)
        {
            var req = await _db.RideRequests.FindAsync(id);
            if (req == null) return NotFound();
            return View(req);
        }

        // 3) UPDATE request - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRequest(int id, RideRequest req)
        {
            if (id != req.RequestId) return BadRequest();
            if (!ModelState.IsValid) return View(req);

            _db.RideRequests.Update(req); // UPDATE
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests), new { passengerId = req.PassengerId });
        }

        // 4) DELETE request - GET
        [HttpGet]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var req = await _db.RideRequests.FindAsync(id);
            if (req == null) return NotFound();
            return View(req);
        }

        // 4) DELETE request - POST
        [HttpPost, ActionName("DeleteRequest")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRequestConfirmed(int id)
        {
            var req = await _db.RideRequests.FindAsync(id);
            if (req == null) return NotFound();

            _db.RideRequests.Remove(req); // DELETE
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(MyRequests), new { passengerId = req.PassengerId });
        }
    }
}

