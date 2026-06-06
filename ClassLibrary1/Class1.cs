using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace ClassLibrary1
{
    public class Class1
    {
        public void temperatura()
        {
            int temperatura;
            Random aleatorio = new Random();

            temperatura = aleatorio.Next(20, 56);

            int numeroAlAzar = aleatorio.Next(1, 6);

            Console.WriteLine("la temperatura es: " + temperatura + "°");
            Console.WriteLine("el piso donde surge el peligro : Piso " + numeroAlAzar);
            Console.WriteLine("---------------------------------------------");

            if (temperatura >= 18 && temperatura <= 25)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("\r Temperatura normal");
                    Console.Beep(1000, 200);
                    Thread.Sleep(500);

                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("\rTemperatura normal..");
                    Console.Beep(1000, 200);
                    Console.WriteLine("\n[Presiona una tecla para cerrar la alerta]");
                    Console.ReadKey();
                    break;

                }
            }
            else if (temperatura >= 26 && temperatura <= 40)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\r¡ALERTA! Temperatura alta...");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Thread.Sleep(500);

                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("\r¡ALERTA! Temperatura alta..");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Console.WriteLine("\n[Presiona una tecla para cerrar la alerta]");
                    Console.ReadKey();
                    break;
                }

            }
            else if (temperatura >= 41)
            {

                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("\r¡ALERTA! Temperatura crítica...");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Console.Beep(1000, 300);
                    Thread.Sleep(500);

                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("\r¡ALERTA! Temperatura crítica...");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Console.Beep(1000, 300);
                    Thread.Sleep(500);

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("\rabriendo aspersores...");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Console.Beep(1000, 300);
                    Thread.Sleep(500);

                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("\rabriendo aspersores...");
                    Console.Beep(1000, 200);
                    Console.Beep(1000, 100);
                    Console.Beep(1000, 300);
                    Thread.Sleep(500); Console.WriteLine("\n[Presiona una tecla para cerrar la alerta]");
                    Console.ReadKey();
                    break;

                }
            }

        }

            
        
    }
}