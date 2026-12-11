using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Diakok
{
    public class  Nev
    {
        public string vezetéknév { get; set; }
        public string keresztnév { get; set; }
       public Nev (string vezetéknév, string keresztnév)
        {
            this.vezetéknév = vezetéknév;
            this.keresztnév = keresztnév;
        }
        public override string ToString()
        {
            return vezetéknév + " " + keresztnév;
        }
    }
    public class Diak
    {
        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }

        public string telefonTípus { get; set; }

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;

        }

    }

}
