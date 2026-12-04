using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eseGiocoDellOca
{
    public class Giocatore
    {
        public int numGiocatore {  get; set; }
        public int posizCasella { get; set; }
        public int turniFermo { get; set; }
        public bool inPrigione { get; set; }
        public bool haVinto { get; set; }

        public Giocatore(int nG)
        {
            this.numGiocatore = nG;
            this.posizCasella = 0;
            this.turniFermo = 0;
            this.inPrigione = false;
            this.haVinto = false;
        }

        public bool bloccato
        {
            get { return turniFermo > 0 || inPrigione; } //bloccato diventa "true" se deve stare fermo per più di 0 turni (casa) oppure se è fermo indefinitamente (prigione)
        }
    }
}
