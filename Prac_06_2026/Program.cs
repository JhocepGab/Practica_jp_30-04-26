using Biblio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prac_06_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            gestor ld = new gestor();
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("1. abrir nueva ventana");
                Console.WriteLine("2. avanzar (alt + tab)");
                Console.WriteLine("3. retroceder (alt + shift + tab)");
                Console.WriteLine("4. Mostrar ventana activa");
                Console.WriteLine("5. Cerrar ventana actual");
                Console.WriteLine("6. mostrar ultima ventana cerrada");
                Console.WriteLine("7. Salir");
                Console.WriteLine("seleccione una opcion:   ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el nombre de la aplicacion:  ");
                        string ap = Console.ReadLine();
                        break;
                    case 2:
                        ld.alttab();
                        break;
                    case 3:
                        ld.altshifttab();
                        break;
                    case 4:
                        ld.mostrarven();
                        Console.ReadKey();
                        break;
                    case 5:
                        ld.cerrarven();
                        break;
                    case 6:
                        ld.papelera.mostrar();

                        break;
                    case 7:
                        break;
                }

            } while (opcion != 7);
        }
    }
}
