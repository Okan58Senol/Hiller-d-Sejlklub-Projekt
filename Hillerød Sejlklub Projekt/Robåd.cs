using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Robåd : Båd
    {
        public string Årer {  get; set; }
        public string Sæder { get; set; }

        public Robåd(int id, string navn, string type, string model, string sejlnummer, string registreringsår, string mål, string årer, string sæder)
            : base(id, navn, type, model, sejlnummer, registreringsår, mål)
        {
            Årer = årer;
            Sæder = sæder;
        }



        public override string ToString()
        {
            return $"{base.ToString()}, Årer: {Årer}, Sæder: {Sæder}";
        }
    }
}
