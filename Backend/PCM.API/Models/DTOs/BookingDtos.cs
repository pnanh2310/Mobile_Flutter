using System.ComponentModel.DataAnnotations;

namespace PCM.API.Models.DTOs
{
    public class CourtDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public decimal PricePerHour { get; set; }
        public string? CourtType { get; set; }
    }

    public class TimeSlotDto
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? BookingId { get; set; }
        public string? BookedBy { get; set; }
    }

    public class CreateBookingDto
    {
        [Required(ErrorMessage = "Court ID is required")]
        public int CourtId { get; set; }

        [Required(ErrorMessage = "Start time is required")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "End time is required")]
        public DateTime EndTime { get; set; }

        public string? Notes { get; set; }
    }

    public class CreateRecurringBookingDto : CreateBookingDto
    {
        [Required(ErrorMessage = "Recurrence rule is required")]
        public string RecurrenceRule { get; set; } = string.Empty; // "Weekly;Mon,Wed,Fri"

        [Range(1, 12, ErrorMessage = "Number of weeks must be between 1 and 12")]
        public int NumberOfWeeks { get; set; } = 4;
    }

    public class BookingDto
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public string CourtName { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsRecurring { get; set; }
        public string? RecurrenceRule { get; set; }
        public int? ParentBookingId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? Notes { get; set; }
    }

    public class CalendarSlotDto
    {
        public DateTime Date { get; set; }
        public List<TimeSlotDto> TimeSlots { get; set; } = new List<TimeSlotDto>();
    }

    public class CancelBookingDto
    {
        public string? Reason { get; set; }
    }
}