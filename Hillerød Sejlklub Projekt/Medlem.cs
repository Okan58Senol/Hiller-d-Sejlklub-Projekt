using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class Medlem
    {
        public string Navn { get; set; }
        public int Id { get; set; }
        public string Email { get; set; }
        public string Adresse { get; set; }
        public string Telefonnummer { get; set; }

        public bool Bestyrelsesmedlem { get; set; }


        public Medlem (string navn, int id, string email, string adresse, string telefonnummer, bool bestyrelsesmedlem)
        {
            Navn = navn;
            Id = id;
            Email = email;
            Adresse = adresse;
            Telefonnummer = telefonnummer;
            Bestyrelsesmedlem = bestyrelsesmedlem;
        }

        public override string ToString()
        {
            return $"{Navn}, {Id}, {Email}, {Adresse}, {Telefonnummer}, {Bestyrelsesmedlem}";
        }

    }
}
