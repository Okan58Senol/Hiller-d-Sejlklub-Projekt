using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Vedligholdelseslog
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Beskrivelse { get; set; }

        public Vedligholdelseslog (int id, string beskrivelse)
        {
            Id = id;
            Beskrivelse = beskrivelse;
        }

        public void GetStatus()
        {




        }

        public override string ToString()
        {
            return $"";
        }



    }
}
