using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class class3
    {
        public void historialdiario()
        {
            Random aleatorio = new Random();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("=================================================");
            Console.WriteLine("          HISTORIAL DIARIO DE 12 HORAS           ");
            Console.WriteLine("=================================================");

            for (int hora = 7; hora <= 19; hora += 2)
            {
                int tempActual = 0;
                string formatoHora = "";

                if (hora < 12)
                {
                    formatoHora = hora + ":00 AM";
                }
                else if (hora == 12)
                {
                    formatoHora = "12:00 PM";
                }
                else
                {
                    formatoHora = (hora - 12) + ":00 PM";
                }

                if (hora == 7 || hora == 9)
                {
                    tempActual = aleatorio.Next(18, 26);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Hora: " + formatoHora + " -> Temp: " + tempActual + "° [Temperatura normal]");
                    Console.Beep(1000, 100);
                }
                else if (hora >= 11 && hora <= 15)
                {
                    tempActual = aleatorio.Next(26, 41);
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Hora: " + formatoHora + " -> Temp: " + tempActual + "° [¡ALERTA! Temperatura alta]");
                    Console.Beep(1200, 100);
                }
                else
                {
                    tempActual = aleatorio.Next(18, 26);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Hora: " + formatoHora + " -> Temp: " + tempActual + "° [Temperatura normal]");
                    Console.Beep(1000, 100);
                }

                Thread.Sleep(300);
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("=================================================");
            Console.WriteLine("\n[Reporte finalizado. Presiona ENTER para continuar]");
            Console.ReadLine();

        }
            }
        }
    

