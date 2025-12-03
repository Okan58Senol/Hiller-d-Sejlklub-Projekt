using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Begivenheder
    {
        public string Navn {  get; set; }
        public string Beskrivelse { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public Begivenheder (string navn, string beskrivelse)
        {
            Navn = navn;
            Beskrivelse = beskrivelse;
        }

        public override string ToString()
        {
            return $"";
        }
    }
}
