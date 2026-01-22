using System;
using System.ComponentModel.DataAnnotations;

namespace DreamsWebsite.Models
{
    namespace DreamWeb.Models
    {
        public enum BookingStatus { Pending, Confirmed, Cancelled }

        public class Booking
        {
            public int Id { get; set; }

            [Required, MinLength(3)]
            public string GuestName { get; set; }

            [Required, EmailAddress]
            public string Email { get; set; }

            [Required, DataType(DataType.Date)]
            public DateTime CheckInDate { get; set; }

            [Required, DataType(DataType.Date)]
            public DateTime CheckOutDate { get; set; }

            [Required]
            public string RoomType { get; set; }

            [Required]
            public BookingStatus Status { get; set; }

            [Range(1, 10)]
            public int NumberOfGuests { get; set; }

            public int TotalNights => (CheckOutDate - CheckInDate).Days;
        }
    }
}
