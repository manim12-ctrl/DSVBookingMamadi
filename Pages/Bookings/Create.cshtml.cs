using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DSVBooking.Models;
using DSVBooking.Services;

public class CreateModel : PageModel
{
    private BookingRepository repo;

    public CreateModel(BookingRepository r)
    {
        repo = r;
    }

    [BindProperty]
    public Booking Booking { get; set; }

    public IActionResult OnPost()
    {
        repo.Add(Booking);
        return RedirectToPage("/Index");
    }
}