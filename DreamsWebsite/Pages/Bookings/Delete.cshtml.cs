using DreamsWebsite.Models.DreamWeb.Models;
using DreamsWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DreamsWebsite.Pages.Bookings
{
    public class DeleteModel : PageModel
    {
        private readonly BookingService _service;

        public DeleteModel(BookingService service)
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
            await _service.DeleteAsync(Booking.Id);
            return RedirectToPage("Index");
        }
    }
}
