using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitEsercitazione2
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("=== CONFIGURAZIONE BIBLIOTECA ===");
            Console.Write("Inserisci il nome della biblioteca: ");
            string Library = Console.ReadLine();
            Console.Write("Inserisci l'indirizzo: ");
            string Adress = Console.ReadLine();
            Console.Write("Orario Apertura (es. 09:00): ");
            string Opening = Console.ReadLine();
            Console.Write("Orario Chiusura (es. 18:00): ");
            string Closing = Console.ReadLine();

            Library MyLibrary = new Library(Library, Adress, Opening, Closing);

            bool IsRunning = true;

        }
    }
}
