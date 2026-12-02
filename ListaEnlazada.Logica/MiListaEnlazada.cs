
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
    }
}
