using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblio
{
    public class Pila
    {
        public Nodo tope = null;
        public void apilar(string nombre)
        {
            Nodo nuevo = new Nodo();
            nuevo.nombre = nombre;
            if (tope == null) 
            {
                tope = nuevo;
            }
            else
            {
                nuevo.siguiente= tope;
                tope = nuevo;
            }
        }
        public void mostrar()
        {
            if (tope != null)
            {
                Console.WriteLine("ultima ventana cerrada:  " + tope.nombre);
            }
        }
    }
}
