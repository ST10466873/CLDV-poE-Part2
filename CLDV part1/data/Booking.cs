using System.ComponentModel.DataAnnotations;

namespace CLDV_part1.data
{
    public class Booking
    {
        public int BookingID { get; set; }

        [Required]
        public int VenueID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date & Time")]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Booking Specialist")]
        public string SpecialistName { get; set; }

        // Navigation properties
        public Venue Venue { get; set; }
        public Event Event { get; set; }
    }
}
