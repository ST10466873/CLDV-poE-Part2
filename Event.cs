using System.ComponentModel.DataAnnotations;

namespace CLDV_part1.Models
s{
    public class Event
    {
        public int EventID { get; set; }

        [Required]
        [Display(Name = "Event Name")]
        public string EventName { get; set; }

        public string Description { get; set; }

        [Display(Name = "Banner URL")]
        public string ImageUrl { get; set; } = "https://via.placeholder.com/300x150";

        // Navigation property
        public ICollection<Booking> Bookings { get; set; }
    }
}
