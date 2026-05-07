//CLDV6211 POE Part2 st10466873
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CLDV6211_Part1.Data;
using CLDV6211_Part1.Models;
using CLDV6211_Part1.ViewModels;
using Azure.Storage.Blobs;

namespace CLDV6211_Part1.Controllers
{
    public class BookingsController : Controller
    {
        private readonly EventEaseDbContext _context;
        private readonly string _blobConnectionString = "UseDevelopmentStorage=true";

        public BookingsController(EventEaseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var bookingsQuery = _context.Bookings
                .Include(b => b.Venue)
                .Include(b => b.Event)
                .Select(b => new BookingViewModel
                {
                    BookingID = b.BookingID,
                    VenueName = b.Venue.Name,
                    EventName = b.Event.EventName,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    SpecialistName = b.SpecialistName,
                    VenueImageUrl = b.Venue.ImageUrl
                });

            if (!string.IsNullOrEmpty(searchString))
            {
                bookingsQuery = bookingsQuery.Where(s => s.EventName.Contains(searchString)
                                               || s.BookingID.ToString() == searchString);
            }

            return View(await bookingsQuery.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                bool isBooked = _context.Bookings.Any(b => b.VenueID == booking.VenueID &&
                    ((booking.StartDate >= b.StartDate && booking.StartDate < b.EndDate) ||
                     (booking.EndDate > b.StartDate && booking.EndDate <= b.EndDate)));

                if (isBooked)
                {
                    TempData["Alert"] = "Validation Error: This venue is already booked for the selected time.";
                    return RedirectToAction(nameof(Create));
                }

                if (imageFile != null)
                {
                    BlobServiceClient blobServiceClient = new BlobServiceClient(_blobConnectionString);
                    BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient("venue-images");
                    await containerClient.CreateIfNotExistsAsync();

                    BlobClient blobClient = containerClient.GetBlobClient(imageFile.FileName);
                    using (var stream = imageFile.OpenReadStream())
                    {
                        await blobClient.UploadAsync(stream, true);
                    }
                    
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(booking);
        }
    }
}