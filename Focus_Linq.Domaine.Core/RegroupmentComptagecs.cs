using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Focus_Linq.Domaine.Core
{
    public class RegroupmentComptagecs
    {
        public int IdCategory { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
        public int nombre { get; set; }
    }
}
