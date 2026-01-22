using DreamsWebsite.Models.DreamWeb.Models;
using DreamsWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DreamsWebsite.Pages.Bookings
{
    public class EditModel : PageModel
    {
        private readonly BookingService _service;

        public EditModel(BookingService service)
        {
            _service = service;
        }

        [BindProperty]
        public Booking Booking { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Booking = await _service.GetByIdAsync(id);

            if (Booking == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if ((Booking.CheckOutDate - Booking.CheckInDate).Days > 14)
            {
                ModelState.AddModelError(string.Empty, "Maximum recommended stay is 14 nights.");
                return Page();
            }

            await _service.UpdateAsync(Booking);
            return RedirectToPage("Index");
        }
    }
}
