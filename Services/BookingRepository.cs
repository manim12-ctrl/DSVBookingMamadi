using System.Collections.Generic;
using System.Linq;
using DSVBooking.Models;

namespace DSVBooking.Services
{
    public class BookingRepository
    {

       public List<MeetingRoom> Rooms = new List<MeetingRoom>()
        {
            new MeetingRoom { Id = 1, Name = "A", Capacity = 5, HasProjector = true },
            new MeetingRoom { Id = 2, Name = "B", Capacity = 10, HasProjector = false }
        };

        public List<Booking> Bookings = new List<Booking>();

        public void Add(Booking b)
        {
            b.Id = Bookings.Count + 1;
            Bookings.Add(b);
        }

        public void Delete(int id)
        {
            var b = Bookings.FirstOrDefault(x => x.Id == id);
            if (b != null) Bookings.Remove(b);
        }




    }
}
