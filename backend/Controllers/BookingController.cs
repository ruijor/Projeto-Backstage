using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
	[Route("api/[controller]")]
	public class BookingController : ControllerBase
	{
		private readonly BookingService _bookingService;

		public BookingController(BookingService bookingService)
		{
			_bookingService = bookingService;
		}

		// GET: api/booking
		[HttpGet]
		public ActionResult<List<Booking>> GetAll()
		{
			return _bookingService.GetAllBookings();
		}

        [HttpGet("studio/{studioId}")]
        public ActionResult<List<Booking>> GetByStudioId(int studioId)
        {
            return _bookingService.GetStudioBookings(studioId);
        }

        // GET: api/booking/service/5
        [HttpGet("service/{serviceId}")]
        public ActionResult<List<Booking>> GetByServiceId(int serviceId)
        {
            return _bookingService.GetServiceBookings(serviceId);
        }

        [HttpGet("user/{userId}")]
        public ActionResult<List<Booking>> GetByUserId(int userId)
        {
            return _bookingService.GetUserBookings(userId);
        }

        // GET: api/booking/band/5
        [HttpGet("band/{bandId}")]
        public ActionResult<List<Booking>> GetByBandId(int bandId)
        {
            return _bookingService.GetBandBookings(bandId);
        }

        // POST: api/booking/{entityId}/{clientId}
        [HttpPost]
        public IActionResult Create([FromBody] BookingPostPut booking)
        {
            _bookingService.AddBooking(booking);
            return CreatedAtAction(nameof(GetAll), null);
        }

        // PUT: api/booking/{id}
        [HttpPut("{id}")]
		public IActionResult Update(int id, [FromBody] BookingPostPut booking)
		{
			_bookingService.UpdateBooking(id, booking);
			return NoContent();
		}

        // PUT: api/booking/{id}/decision?cancel=true
        [HttpPut("{id}/decision")]
        public IActionResult Decision(int id, [FromQuery] bool cancel)
        {
            _bookingService.SetBookingDecision(id, cancel);
            return NoContent();
        }
    }
}
