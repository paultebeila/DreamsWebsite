using DreamsWebsite.Models.DreamWeb.Models;
using DreamsWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DreamsWebsite.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly BookingService _service;
        public IndexModel(BookingService service) => _service = service;

        public List<Booking> Bookings { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public string? FilterRoomType { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? FilterStatus { get; set; }

        public async Task OnGetAsync()
        {
            BookingStatus? statusFilter = null;
            if (Enum.TryParse<BookingStatus>(FilterStatus, out var s))
            {
                statusFilter = s;
            }

            Bookings = await _service.GetAllAsync(FilterRoomType, statusFilter);
        }
    }
}
