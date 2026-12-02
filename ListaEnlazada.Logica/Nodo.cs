// Commit 1: Creación de la estructura inicial del proyecto y clase Nodo.
// Descripción técnica:
// Se crea la estructura inicial de la solución y el espacio de nombres
// MiListaEnlazada. La clase Nodo guarda un dato entero y una referencia
// al siguiente nodo de la lista.
namespace EDD_ListaEnlazada_Eivin_Monroy_Lopez
{
    namespace MiListaEnlazada
    {
        public class Nodo
        {
            public int Dato;
            public Nodo Siguiente;

            public Nodo(int dato)
            {
                Dato = dato;
                Siguiente = null;
            }
        }
    }
}
