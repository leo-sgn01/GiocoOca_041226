using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eseGiocoDellOca
{
    public enum Effetto
    {
        Nessuno,
        Oca,
        Ponte,
        Casa,
        Prigione,
        Labirinto,
        Scheletro
    }

    public class Casella
    {
        public int numeroCasella { get; set; }
        public Effetto effettoCasella { get; set; }
        public bool haGiocatore = false;

        public Casella(int nC, Effetto effCas)
        {
            this.numeroCasella = nC;
            this.effettoCasella = effCas;
        }
    }
}
