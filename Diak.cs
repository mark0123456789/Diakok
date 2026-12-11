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
        public string vezeteknev { get; set; }
        public string Kerestnev { get; set; }
        Nev(string vezeteknev, string Kerestnev)
        {
            this.vezeteknev = vezeteknev;
            this.Kerestnev = Kerestnev;
        }
    }
    public class Diak
    {
        public Nev Név { get; set; }
        public string Telefonszam { get; set; }
        public string Email { get; set; }
        public int Zsebbpénz { get; set; }

        public string Telefontípus { get; set; }

        public Diak(Nev név, string telefonszam, string email, int zsebpénz, string telefontípus)
        {
            Név = név;
            Telefonszam = telefonszam;
            Email = email;
            Zsebbpénz = zsebpénz;
            Telefontípus = telefontípus;
        }

    }

}
