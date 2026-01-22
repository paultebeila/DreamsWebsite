using DreamsWebsite.Models.DreamWeb.Models;
using DreamsWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DreamsWebsite.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly BookingService _service;
        public CreateModel(BookingService service) => _service = service;

        [BindProperty]
        public Booking Booking { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if ((Booking.CheckOutDate - Booking.CheckInDate).Days > 14)
            {
                ModelState.AddModelError(string.Empty, "Warning: Max stay is 14 nights.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _service.CreateAsync(Booking);
            return RedirectToPage("Index");
        }
    }
}
