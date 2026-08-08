using System.ComponentModel.DataAnnotations;

namespace Manzano_Conference_Attendee_Monitoring_System.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        [Required]
        public string TicketNumber { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string? Organization { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? EventName { get; set; }

        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }

        public string? Status { get; set; }
        public string? Notes { get; set; }
    }
}