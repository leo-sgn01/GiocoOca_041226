using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace eseGiocoDellOca
{
    public class Program
    {
        static void Main(string[] args)
        {
            Tabellone tabelloneGioco = new Tabellone();
            tabelloneGioco.evento += StampaEvento; //iscrizione del metodo StampaEvento all'evento di tabelloneGioco

            Giocatore[] giocatori = { new Giocatore(1), new Giocatore(2) };
            Random dadi = new Random();

            WriteLine("===== GIOCO DELL'OCA =====");
            WriteLine("Casella di partenza = 0, casella d'arrivo = 63\n");

            int turno = 0;
            while (!giocatori[0].haVinto && !giocatori[1].haVinto)
            {
                Giocatore giocatoreTurno = giocatori[turno % 2];
                Giocatore altroGiocatore = giocatori[(turno + 1) % 2];

                WriteLine($"-- TURNO ATTUALE: Giocatore {giocatoreTurno.numGiocatore} (casella {giocatoreTurno.posizCasella})");

                if(giocatoreTurno.bloccato)
                {
                    if(giocatoreTurno.inPrigione)
                    {
                        WriteLine($"G{giocatoreTurno.numGiocatore} è in prigione: salta il turno");
                    }
                    else
                    {
                        WriteLine($"G{giocatoreTurno.numGiocatore} è in casa: salta il turno (mancano {giocatoreTurno.turniFermo - 1} turni al movimento)");
                        giocatoreTurno.turniFermo--;
                    }
                    turno++;
                    WriteLine();
                    continue;
                }

                WriteLine("Premere INVIO per lanciare i dadi..");
                ReadLine();

                int dado1 = dadi.Next(1, 7);
                int dado2 = dadi.Next(1, 7);
                WriteLine($"Lancio dei dadi: {dado1} + {dado2} = {(dado1 + dado2)}");

                tabelloneGioco.MuoviPedina(giocatoreTurno, altroGiocatore, (dado1 + dado2));

                turno++;
                WriteLine();
            }

            WriteLine("\nPartita terminata. Premi un tasto per uscire..");
            ReadKey();
        }

        static void StampaEvento(string messaggio)
        {
            WriteLine(" >> " + messaggio);
        }
    }
}
