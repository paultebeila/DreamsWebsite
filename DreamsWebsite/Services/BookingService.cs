using DreamsWebsite.Models.DreamWeb.Models;

namespace DreamsWebsite.Services
{
    public class BookingService
    {
        private readonly HttpClient _client;

        public BookingService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("DreamAPI");
        }

        public async Task<List<Booking>> GetAllAsync(string? roomType, BookingStatus? status)
        {
            var url = "api/bookings/all";
            if (!string.IsNullOrEmpty(roomType) || status.HasValue)
            {
                var query = "?";
                if (!string.IsNullOrEmpty(roomType))
                {
                    query += $"roomType={roomType}&";
                }
                if (status.HasValue)
                {
                    query += $"status={status.Value}&";
                }
                url += query.TrimEnd('&');
            }
            return await _client.GetFromJsonAsync<List<Booking>>(url) ?? new List<Booking>();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _client.GetFromJsonAsync<Booking>($"api/bookings/{id}");
        }

        public async Task CreateAsync(Booking booking)
        {
            await _client.PostAsJsonAsync("api/bookings/book", booking);
        }

        public async Task UpdateAsync(Booking booking)
        {
            await _client.PutAsJsonAsync($"api/bookings/update/{booking.Id}", booking);
        }

        public async Task DeleteAsync(int id)
        {
            await _client.DeleteAsync($"api/bookings/delete/{id}");
        }
    }
}
