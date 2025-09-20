using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly RatingService _ratingService;

        public RatingController(RatingService ratingService)
        {
            _ratingService = ratingService;
        }

        // GET: api/rating
        [HttpGet]
        public ActionResult<List<Rating>> GetAllRatings()
        {
            return _ratingService.GetAllRatings();
        }

        // GET: api/rating/booking/5
        [HttpGet("booking/{bookingId}")]
        public ActionResult<Rating> GetByBookingId(int bookingId)
        {
            var rating = _ratingService.GetRatingByBookingId(bookingId);
            if (rating == null)
            {
                return NotFound();
            }
            return rating;
        }

        [HttpGet("studio/{entityId}")]
        public ActionResult<List<Rating>> GetRatingsByStudioEntityId(int entityId)
        {
            var ratings = _ratingService.GetRatingsForStudio(entityId);
            return Ok(ratings);
        }

        // POST: api/rating
        [HttpPost]
        public IActionResult CreateRating([FromBody] RatingPostPut rating)
        {
            _ratingService.AddRating(rating);
            return Ok(new { message = "Avaliação criada com sucesso." });
        }

        // PUT: api/rating/5
        [HttpPut("{id}")]
        public IActionResult UpdateRating(int id, [FromBody] RatingPostPut rating)
        {
            _ratingService.UpdateRating(id, rating);
            return Ok(new { message = "Avaliação atualizada com sucesso." });
        }

        // DELETE: api/rating/5
        [HttpDelete("{id}")]
        public IActionResult DeleteRating(int id)
        {
            _ratingService.DeleteRating(id);
            return Ok(new { message = "Avaliação eliminada com sucesso." });
        }
    }
}