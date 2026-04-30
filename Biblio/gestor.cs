using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblio
{
    public class gestor
    {
        public Nodo activa = null;
        public Pila papelera = new Pila();
        public void abrir(string nombre)
        {
            Nodo nueva = new Nodo();
            if (activa == null )
            {
                nueva.siguiente = nueva;
                nueva.anterior = nueva;
                activa = nueva;
            }
            else
            {
                Nodo ultima = nueva.anterior;
                ultima.siguiente = nueva;
                nueva.siguiente = activa;
                activa.anterior = nueva;
                activa = nueva;
            }
            Console.WriteLine("Se abrio:    "+nombre);
        }
        public void alttab()
        {
            if (activa != null)
            {
                activa = activa.siguiente;
                Console.WriteLine(" (alt + tap) cambiaste a:  " + activa.nombre);
            }
        }
        public void altshifttab()
        {
            if (activa == null)
            {
                activa = activa.anterior;
                Console.WriteLine("(alt + shift + tab) regresaste a :"+activa.nombre);
            }
        }
        public void mostrarven()
        {
            if (activa == null)
            {
                Console.WriteLine("Estas en el escritorio (0 ventanas)");
            }
            else
            {
                Console.WriteLine("Ventana activa: " + activa.nombre);
            }
        }
        public void cerrarven()
        {
            if (activa != null)
            {
                Console.WriteLine("cerrando ventana:    " + activa.nombre);
                papelera.apilar(activa.nombre);
            }
            if (activa.siguiente == activa)
            {
                activa = null;
            }
            else
            {
                Nodo previa = activa.siguiente;
                Nodo proxima = activa.siguiente;
                previa.siguiente= proxima;
                previa.anterior = previa;
                activa = proxima;
            }
        }
    }
}
