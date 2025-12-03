using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillerød_Sejlklub_Projekt
{
    public class BådeRegister
    {
        private Dictionary<int, Båd> både = new Dictionary<int, Båd>();

        public void OpretBåd(Båd båd)
        {
            både[båd.Id] = båd;
        }

        public Båd HentBåd(int bådId)
        {
            både.TryGetValue(bådId, out Båd båd);
            return båd;
        }

        public void OpdaterBåd(int bådId, Båd opdateretBåd)
        {
            if (både.ContainsKey(bådId))
            {
                både[bådId] = opdateretBåd;
            }
        }

        public Båd SøgBåd(int bådId)
        {
            return HentBåd(bådId);
        }
    }
}
