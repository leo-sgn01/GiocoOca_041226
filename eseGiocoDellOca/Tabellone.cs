using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eseGiocoDellOca
{
    public class Tabellone
    {
        public const int casellaFine = 63;
        public Casella[] caselle { get; private set; }

        public event Action<string> evento;

        public Tabellone()
        {
            caselle = new Casella[casellaFine + 1];
            for(int i = 0; i < casellaFine; i++)
            {
                caselle[i] = new Casella(i, Effetto.Nessuno);
            }

            int[] caselleOca = { 5, 9, 18, 27, 36, 45, 54 };
            foreach (int n in caselleOca)
                caselle[n].effettoCasella = Effetto.Oca;

            caselle[6].effettoCasella = Effetto.Ponte;
            caselle[19].effettoCasella = Effetto.Casa;
            caselle[31].effettoCasella = Effetto.Prigione;
            caselle[42].effettoCasella = Effetto.Labirinto;
            caselle[58].effettoCasella = Effetto.Scheletro;
        }

        private void Notifica(string messaggio)
        {
            if (evento != null)
                evento(messaggio); //generato evento con parametro messaggio
        }

        private int CalcolaArrivo(int casStand, int passi)
        {
            int arrivo = casStand + passi;
            if(arrivo > casellaFine)
            {
                int oltre = arrivo - casellaFine;
                arrivo = casellaFine - oltre;
                Notifica($"Lancio troppo alto: arrivo alla fine ma torno indietro di {oltre}");
            }

            return arrivo;
        }

        public void MuoviPedina(Giocatore g1, Giocatore g2, int passi)
        {
            int casellaStand = g1.posizCasella; //variabile usata per controllo "collisione"

            g1.posizCasella = CalcolaArrivo(casellaStand, passi);
            Notifica($"Giocatore n°{g1.numGiocatore}: da casella {casellaStand} fa {passi}, arriva a casella {g1.posizCasella}");

            ApplicaEffetti(g1, g2, passi);

            if (g1.haVinto) return;

            if(!g1.inPrigione && g2.posizCasella == g1.posizCasella && g1.posizCasella > 0)
            {
                Notifica($"Collisione! Giocatore {g1.numGiocatore} ({g1.posizCasella}) scambia posti con Giocatore {g2.numGiocatore} ({g2.posizCasella})");
                g2.posizCasella = casellaStand;
                g2.turniFermo = 0; //se era fermo, riparte da nuova casella
                g2.inPrigione = false; //se era in prigione, fa cambio ed esce: può muoversi
            }
        }

        private void ApplicaEffetti(Giocatore g1, Giocatore g2, int passi)
        {
            bool ripetiMossa = true;

            while(ripetiMossa)
            {
                ripetiMossa = false;
                Casella cas = caselle[g1.posizCasella];

                switch(cas.effettoCasella)
                {
                    case Effetto.Oca:
                        Notifica($"Casella {cas.numeroCasella} = Oca! G{g1.numGiocatore} avanza di {passi} caselle");
                        g1.posizCasella = CalcolaArrivo(g1.posizCasella, passi);
                        ripetiMossa = true;
                        break;

                    case Effetto.Ponte:
                        Notifica($"Casella {cas.numeroCasella} = Ponte! G{g1.numGiocatore} ripete {passi} passi");
                        g1.posizCasella = CalcolaArrivo(g1.posizCasella, passi);
                        ripetiMossa = true;
                        break;

                    case Effetto.Casa:
                        g1.turniFermo = 3;
                        Notifica($"Casella {cas.numeroCasella} = Labirinto! G{g1.numGiocatore} fermo per tre turni");
                        break;

                    case Effetto.Prigione:
                        if(g2.posizCasella == cas.numeroCasella && g2.inPrigione)
                        {
                            g2.inPrigione = false;
                            Notifica($"G{g2.numGiocatore} liberato dalla prigione");
                        }
                        g1.inPrigione = true;
                        Notifica($"Casella {cas.numeroCasella} = Prigione! G{g1.numGiocatore} fermo finche non passa G{g2.numGiocatore}");
                        break;

                    case Effetto.Labirinto:
                        g1.posizCasella = 39;
                        Notifica($"Casella {cas.numeroCasella} = Labirinto! G{g1.numGiocatore} torna a casella 39");
                        break;

                    case Effetto.Scheletro:
                        g1.posizCasella = 1;
                        Notifica($"Casella {cas.numeroCasella} = Scheletro! G{g1.numGiocatore} torna a casella 1!");
                        break;
                }

                if(g1.posizCasella == casellaFine)
                {
                    g1.haVinto = true;
                    Notifica($"G{g1.numGiocatore} ha vinto il gioco!");
                    return;
                }
            }
        }
    }
}
