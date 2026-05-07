using System.ComponentModel.DataAnnotations;

namespace CLDV_part1.Models
{
    public class Venue
    {
        public int VenueID { get; set; }

        [Required]
        [Display(Name = "Venue Name")]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        [Range(1, 10000)]
        public int Capacity { get; set; }

        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = "https://via.placeholder.com/150";

        // Navigation property
        public ICollection<Booking> Bookings { get; set; }
    }
}
