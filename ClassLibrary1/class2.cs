using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class class2
    {
        public void aspersores()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("abriendo aspersores...\n");

                Console.WriteLine(" ▓▓▓▓▓▓▓      ");
                Console.WriteLine("▓piso 5 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 4 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 3 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 2 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 1 ▓");
                Console.WriteLine("▓       ↕     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");

                Console.Beep(1000, 200);
                Thread.Sleep(500);

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("abriendo aspersores...\n");

                Console.WriteLine(" ▓▓▓▓▓▓▓      ");
                Console.WriteLine("▓piso 5 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 4 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 3 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 2 ▓");
                Console.WriteLine("▓       ▓     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");
                Console.WriteLine("▓piso 1 ▓");
                Console.WriteLine("▓       ↕     ");
                Console.WriteLine("▒▒▒▒▒▒▒▒▒     ");

                Console.Beep(1000, 200);
                Thread.Sleep(500);
            }


            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n[Presiona ENTER para cerrar la alerta]");

            Console.ReadLine(); 
            Console.Clear();

            Console.WriteLine("cerrando aspersores");
        }
    }
}
