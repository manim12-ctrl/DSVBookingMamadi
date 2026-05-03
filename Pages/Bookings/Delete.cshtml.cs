using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DSVBooking.Services;

namespace DSVBooking.Pages.Bookings
{
    public class DeleteModel : PageModel
    {
        private BookingRepository _repo;

        public DeleteModel(BookingRepository repo)
        {
            _repo = repo;
        }

        public IActionResult OnGet(int id)
        {
            _repo.Delete(id);
            return RedirectToPage("/Index");
        }
    }
}