using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Blog
    {

        public string Titel {  get; set; }
        public string Tekst { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public Blog(string titel, string tekst)
        {
            Titel = titel;
            Tekst = tekst;
        }

        public override string ToString()
        {
            return $"Titel: {Titel} - Tektst: {Tektst}";
        }
    }
}
