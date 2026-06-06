using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ClassLibrary1;
namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
            
            Console.WriteLine("▓▒sistema de seguridad contra incendios▒▓");
            Console.WriteLine("♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣");
            Console.WriteLine("♣iniciando monitoreo constante de sensores....       ♣");
            Console.WriteLine("♣----------------------------------------------------♣");
            Console.WriteLine("♣1.analizando temperatura de todas las habitaciones  ♣");
            Console.WriteLine("♣2.abrir aspersores en todo el edificio              ♣");
            Console.WriteLine("♣3.historial de temperatura general                  ♣");
            Console.WriteLine("♣4.historial de temperatura diaria                   ♣");
            Console.WriteLine("♣5.cerrar el sistema                                 ♣");
            Console.WriteLine("♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣♣");
            int opciones;
            opciones = int.Parse(Console.ReadLine());
            switch (opciones)
            {
                case 1:
                   Console.WriteLine("analizando temperatura de todos los pisos");
                    if (opciones == 1)
                    {
                        Console.WriteLine("!!!!!!!!!!!!alerta de incendio!!!!!!!!!!!");
                        Console.Beep(1000, 200);
                        Console.Beep(2000, 700);
                        Console.WriteLine("!!!!!!!!!!!!alerta de incendio!!!!!!!!!!!");
                        Console.Beep(2000, 700);
                        Console.Beep(1000, 200);
                        Console.WriteLine("2.precione para iniciar el escaneo ");
                        Console.WriteLine("3.falsa alarma ");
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

                        if (opciones == 1)
                        {
                            Console.WriteLine("escaneando temperatura");
                            Thread.Sleep(1000);
                            Console.Beep(1000, 600);
                            Console.Beep(2000, 200);
                            Console.Beep(5000, 800);
                            Class1 miobjeto = new Class1();
                            miobjeto.temperatura();



                        }
                        Thread.Sleep(1000);
                        Console.ReadLine();
                    }
                    break;
                    case 2:
                    if (opciones == 2)
                    {
                        Console.WriteLine("abriendo aspersores en todo el edificio");
                        Thread.Sleep(1000);
                        Console.Beep(1000, 600);
                        Console.Beep(2000, 200);
                        Console.Beep(5000, 800);
                        class2 miobjeto = new class2();
                        miobjeto.aspersores();
                    }
                    break;

                    
                case 3:
                    Console.WriteLine("historial de temperatura general");
                    if (opciones == 3)
                    {
                        Console.WriteLine(" proximo");

                    }
                    break;
                case 4:
                    Console.WriteLine("historial de temperatura diaria");
                    if (opciones == 4)
                    {
                        class3 miobjeto = new class3();
                        miobjeto.historialdiario();
                    }
                    break;
                case 6:
                    Console.WriteLine("analizar rango de los aspersores y sensores");
                    break;
            }
            
          
            }
            
           
            
           
            

        
    }
}
