using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class Bookingcontrollers : Controller
    {
        private readonly EventEaseDbContext _context;

        public Bookingcontrollers(EventEaseDbContext context)
        {
            _context = context;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueID,EventID,StartDate,EndDate,SpecialistName")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                bool isBooked = _context.Bookings.Any(b =>
                    b.VenueID == booking.VenueID &&
                    ((booking.StartDate >= b.StartDate && booking.StartDate < b.EndDate) ||
                     (booking.EndDate > b.StartDate && booking.EndDate <= b.EndDate) ||
                     (booking.StartDate <= b.StartDate && booking.EndDate >= b.EndDate)));

                if (isBooked)
                {
                    ModelState.AddModelError("", "The selected venue is already booked for these dates.");
                    ViewData["EventID"] = new SelectList(_context.Events, "EventID", "EventName", booking.EventID);
                    ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "Name", booking.VenueID);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }

        
    }
}