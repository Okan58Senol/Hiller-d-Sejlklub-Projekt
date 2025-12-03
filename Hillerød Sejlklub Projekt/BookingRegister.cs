using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class BookingRegister
    {
        // Liste til at gemme bookinger
        private List<Booking> bookinger = new List<Booking>();

        // Tilføj en booking 
        public void AddBooking(Booking booking)
        {
            if (booking == null)
                return;

            bookinger.Add(booking);
        }

        // Fjern booking
        public void RemoveBooking(Booking booking)
        {
            if (booking == null)
                return;

            bookinger.Remove(booking);
        }

        // Find booking via medlem 
        public Booking FindMedlem(Medlem medlem)
        {
            foreach (var booking in bookinger)
            {
                if (booking.Medlem == medlem)
                    return booking;
            }

            return null;
        }
        // Find booking via båd
        public Booking FindBåd(string bådNavn)
        {
            foreach (Booking b in bookinger)
            {
                if (b.Båd == bådNavn)
                {
                    return b;
                }
            }

            return null;
        }

    }


}
