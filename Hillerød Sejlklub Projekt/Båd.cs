using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Både
    {
        public int Id { get; set; }
        public string Navn { get; set; }
        public string Type { get; set; }
        public string Model { get; set; }
        public string Sejlnummer { get; set; }
        public string Registreringsår { get; set; }
        public string Mål {  get; set; }

        public Både (int id, string navn, string type, string model, string sejlnummer, string registeringsår, string mål) 
        { 
            Id = id;
            Navn = navn;
            Type = type;
            Model = model;
            Sejlnummer = sejlnummer;
            Registreringsår = registeringsår;
            Mål = mål;
        }

        public override string ToString()
        {
            return $"ID: {Id} Navn: {Navn} Type: {Type} Model: {Model} Sejlnummer: {Sejlnummer} Registreringsår: {Registreringsår} Mål: {Mål}";
        }

    }
}
