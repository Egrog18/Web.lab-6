using Microsoft.AspNetCore.Mvc;
using WebApi.Services;
using WebApi.Models;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DealersController : ControllerBase
    {
        private readonly DatabaseService _db;

        public DealersController(DatabaseService db)
        {
            _db = db;
        }

        // GET: api/dealers
        [HttpGet]
        public IActionResult GetDealers()
        {
            return Ok(_db.GetDealers());
        }

        // GET: api/dealers/5
        [HttpGet("{id}")]
        public IActionResult GetDealer(int id)
        {
            var d = _db.GetDealerById(id);
            if (d == null) return NotFound();

            return Ok(d);
        }

        // POST: api/dealers
        [HttpPost]
        public IActionResult CreateDealer([FromBody] Dealer dealer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = _db.CreateDealer(dealer);

            return CreatedAtAction(nameof(GetDealer), new { id = newId }, dealer);
        }

        // PUT: api/dealers/5
        [HttpPut("{id}")]
        public IActionResult UpdateDealer(int id, [FromBody] Dealer dealer)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dealer.Id = id;

            var updated = _db.UpdateDealer(dealer);
            if (!updated) return NotFound();

            return NoContent();
        }

        // DELETE: api/dealers/5
        [HttpDelete("{id}")]
        public IActionResult DeleteDealer(int id)
        {
            var deleted = _db.DeleteDealer(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
