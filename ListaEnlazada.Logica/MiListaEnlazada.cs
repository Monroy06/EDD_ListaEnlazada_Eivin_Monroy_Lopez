
using System;


// Commit 2: Implementación de la lista enlazada y operaciones básicas.
// Descripción técnica:
// Se implementaron los métodos Agregar, Insertar, Eliminar y ToString.
// También se controla el inicio, el final y la cantidad de nodos.

namespace EDD_ListaEnlazada_Eivin_Monroy_Lopez
{
    public class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;


        // Indica si la lista está vacía.
        public bool EstaVacia
        {
            get { return _inicio == null; }
        }

        // Devuelve la cantidad de nodos.
        public int Cantidad
        {
            get { return _cantidad; }
        }

        // Agrega un nodo al final de la lista.
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (_inicio == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }

            _cantidad++;
        }

        // Inserta un nodo en la posición indicada.
        public void Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
            {
                throw new Exception("La posición no es válida");
            }

            Nodo nuevo = new Nodo(dato);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;

                if (_fin == null)
                {
                    _fin = nuevo;
                }
            }
            else if (posicion == _cantidad)
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            else
            {
                Nodo actual = _inicio;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }

            _cantidad++;
        }

        // Elimina el nodo que está en la posición indicada.
        public void Eliminar(int posicion)
        {
            if (_inicio == null)
            {
                throw new Exception("La lista está vacía");
            }

            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("La posición no es válida");
            }

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;

                if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo actual = _inicio;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }

                actual.Siguiente = actual.Siguiente.Siguiente;

                if (actual.Siguiente == null)
                {
                    _fin = actual;
                }
            }

            _cantidad--;
        }

        // Recorre la lista y devuelve sus datos como texto.
        public override string ToString()
        {
            if (_inicio == null)
            {
                return "Está vacía";
            }

            string cadena = "";
            Nodo actual = _inicio;

            while (actual != null)
            {
                cadena += actual.Dato + "\t";
                actual = actual.Siguiente;
            }

            return cadena;
        }

        // Comprueba si un número es par.
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // Comprueba si un número es primo.
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
            {
                return false;
            }

            for (int i = 2; i <= numero / i; i++)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        // Obtiene una nueva lista con los números pares.
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();

            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    pares.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return pares;
        }

        // Obtiene una nueva lista con los números primos.
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();

            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    primos.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return primos;
        }


        // Commit 4: Implementación de algoritmos de búsqueda.
        // Descripción técnica:
        // Se recorre la lista para encontrar la primera coincidencia,
        // contar las comparaciones y obtener todas las posiciones encontradas.

        // Busca un dato en la lista y devuelve su primera posición.
        public int BusquedaSecuencial(int dato)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // Busca un dato y cuenta las comparaciones realizadas.
        public int BusquedaSecuencialMejorada(int dato, out int comparaciones)
        {
            Nodo actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // Obtiene todas las posiciones donde aparece el dato buscado.
        public MiListaEnlazada BuscarTodos(int dato)
           
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    posiciones.Agregar(posicion);
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return posiciones;
        }


        // Commit 5: Métodos de ordenamiento.

        // Ordena los datos de menor a mayor utilizando burbuja.
        public void OrdenarBurbuja()
        {
            if (_inicio == null)
            {
                return;
            }

            bool intercambio;

            do
            {
                intercambio = false;
                Nodo actual = _inicio;

                while (actual.Siguiente != null)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int temporal = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temporal;

                        intercambio = true;
                    }

                    actual = actual.Siguiente;
                }

            } while (intercambio);
        }

        // Ordena la lista seleccionando el menor dato en cada recorrido.
        public void OrdenarSeleccion()
        {
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo menor = actual;
                Nodo siguiente = actual.Siguiente;

                while (siguiente != null)
                {
                    if (siguiente.Dato < menor.Dato)
                    {
                        menor = siguiente;
                    }

                    siguiente = siguiente.Siguiente;
                }

                int temporal = actual.Dato;
                actual.Dato = menor.Dato;
                menor.Dato = temporal;

                actual = actual.Siguiente;
            }
        }

        // Ordena los datos insertando cada nodo en su posición correcta.
        public void OrdenarInsercion()
        {
            Nodo ordenada = null;
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo siguiente = actual.Siguiente;

                if (ordenada == null || ordenada.Dato >= actual.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo auxiliar = ordenada;

                    while (auxiliar.Siguiente != null &&
                           auxiliar.Siguiente.Dato < actual.Dato)
                    {
                        auxiliar = auxiliar.Siguiente;
                    }

                    actual.Siguiente = auxiliar.Siguiente;
                    auxiliar.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada;
            _fin = _inicio;

            while (_fin != null && _fin.Siguiente != null)
            {
                _fin = _fin.Siguiente;
            }
        }

        // Modifica el dato almacenado en una posición.
        public void Cambiar(int posicion, int nuevoDato)
        {
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new Exception("La posición no es válida.");
            }

            Nodo actual = _inicio;

            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente;
            }

            actual.Dato = nuevoDato;
        }

        // Elimina la primera aparición de un valor.
        public bool EliminarPorValor(int dato)
        {
            if (_inicio == null)
            {
                return false;
            }

            if (_inicio.Dato == dato)
            {
                _inicio = _inicio.Siguiente;
                _cantidad--;

                if (_inicio == null)
                {
                    _fin = null;
                }

                return true;
            }

            Nodo actual = _inicio;

            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Dato == dato)
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    _cantidad--;

                    if (actual.Siguiente == null)
                    {
                        _fin = actual;
                    }

                    return true;
                }

                actual = actual.Siguiente;
            }

            return false;
        }

        // Llena la lista con una cantidad de números aleatorios.
        // Reemplaza el contenido anterior.
        public void Llenar(int cantidad)
        {
            if (cantidad < 0)
            {
                throw new Exception("La cantidad no puede ser negativa.");
            }

            _inicio = null;
            _fin = null;
            _cantidad = 0;

            Random aleatorio = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                Agregar(aleatorio.Next(0, 1001));
            }
        }

         



    }
}
            