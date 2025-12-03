using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class MedlemRegister
    {


        public Dictionary<int, Medlem> medlemmer = new Dictionary<int, Medlem>();

        public void AddMedlem(int medlemsnummer, Medlem medlem)
        {
            if (medlemmer.ContainsKey(medlemsnummer))
                throw new InvalidOperationException("Medlemsnummer findes allerede.");

            medlemmer.Add(medlemsnummer, medlem);
        }


        public Medlem GetMedlem(int medlemsnummer)
        {
            if (medlemmer.TryGetValue(medlemsnummer, out Medlem medlem))

            {
                return medlem;
            }

            return null;
        }

        public Medlem SletMedlem(int medlemsnummer)
        {
            if (medlemmer.TryGetValue(medlemsnummer, out Medlem medlem))
            {
                medlemmer.Remove(medlemsnummer);
                return medlem; 
            }

            return null; 
        }


        public string PrintAllMedlemmer()
        {
            string result = "Medlemsliste:\n";

            foreach (var pair in medlemmer)
            {
                result += $"- {pair.Value.Navn}\n";
            }

            return result;
        }


        public Medlem SearchMedlem(string kriterie)
        {
            string søgeord = kriterie.ToLower();

            foreach (Medlem medlem in medlemmer.Values)
            {
                if (medlem.Navn.ToLower().Contains(søgeord))
                {
                    return medlem;
                }
            }

            return null; 
        }

    }
}
