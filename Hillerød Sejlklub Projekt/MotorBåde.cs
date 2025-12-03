using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class MotorBåde : Både
    {
        public string Motoroplysninger {  get; set; }
        public string HK {  get; set; }




        public MotorBåde(int id, string navn, string type, string model, string sejlnummer, string byggeår, string mål, string motorOplysninger, string hk)
            
            : base(id, navn, type, model, sejlnummer, byggeår, mål)

        {

            Motoroplysninger = motorOplysninger;
            HK = hk;

            
        }



        public override string ToString()
        {
            return $"{base.ToString()} - Motor: {Motoroplysninger} - Antal hestekræfter: {HK}";
        }




    }
}

