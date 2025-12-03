using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Booking
    {
        public int BookingId { get; set; }
        public DateTime Startdato { get; set; } 
        public DateTime Slutdato { get; set; }
        public string Afgangssted { get; set; } 
        public Medlem Medlem  {  get; set; }
        public string Båd {  get; set; }

        public Booking(int bookingid, DateTime startsdato, DateTime slutdato, string afgangssted, Medlem medlem, string båd)
        {
            BookingId = bookingid;
            Startdato = startsdato;
            Slutdato = slutdato;
            Afgangssted = afgangssted;
            Medlem = medlem;
            Båd = båd;
        }

        public int BeregnVarighed()
        {
                TimeSpan varighed = Slutdato - Startdato;
                return varighed.Days;
        }

        

        public override string ToString()
        {
            return $"BookingId: {BookingId}, Medlem: {Medlem.Navn}, Båd: {Båd}, Afgangssted: {Afgangssted}, Start: {Startdato.ToShortDateString()}, Slut: {Slutdato.ToShortDateString()}, Varighed: {BeregnVarighed()} dage";
        }

    }
}

