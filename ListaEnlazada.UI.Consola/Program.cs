

using System;
using System.Diagnostics;
using EDD_ListaEnlazada_Eivin_Monroy_Lopez;

namespace ListaEnlazada.UI.Consola
{
    public class Program
    {
         public static MiListaEnlazada lista = new MiListaEnlazada();
        // Commit 5: ejecuta las operaciones y los ordenamientos de la lista.
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                //Agregamos 1 opcion (15) extra para cargar los 50 000 datos sin nesecidad di ingresarlos uno por uno
                Console.Clear();

                Console.WriteLine("========== LISTA ENLAZADA ==========");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar lista");
                Console.WriteLine("6. Llenar aleatoriamente");
                Console.WriteLine("7. Obtener pares");
                Console.WriteLine("8. Obtener primos");
                Console.WriteLine("9. Búsqueda secuencial");
                Console.WriteLine("10. Búsqueda mejorada");
                Console.WriteLine("11. Buscar todos");
                Console.WriteLine("12. Ordenamiento burbuja");
                Console.WriteLine("13. Ordenamiento selección");
                Console.WriteLine("14. Ordenamiento inserción");
                Console.WriteLine("15. Cargar 500,001 datos");
                Console.WriteLine("16. Salir");
                Console.WriteLine("====================================");

                opcion = LeerEntero("Selecciona una opción: ");

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            Agregar();
                            break;
                        case 2:
                            Insertar();
                            break;
                        case 3:
                            Eliminar();
                            break;
                        case 4:
                            Cambiar();
                            break;
                        case 5:
                            Console.WriteLine(lista);
                            break;
                        case 6:
                            Llenar();
                            break;
                        //actualisamos para que mida los tiempos
                        case 7:
                            ObtenerPares();
                            break;

                        case 8:
                            ObtenerPrimos();
                            break;
                        case 9:
                            BusquedaSecuencial();
                            break;
                        case 10:
                            BusquedaMejorada();
                            break;
                        case 11:
                            BuscarTodos();
                            break;
                        case 12:
                            Ordenar(1);
                            break;
                        case 13:
                            Ordenar(2);
                            break;
                        case 14:
                            Ordenar(3);
                            break;
                        case 15:
                            PruebaCarga();
                            break;

                        case 16:
                            Console.WriteLine("Saliendo del programa...");
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                if (opcion != 15)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 15);
        }

        // Lee un número entero desde la consola.
        static int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Ingresa un número válido: ");
            }

            return numero;
        }

        // Pide un dato y lo agrega a la lista.
        // Pide cuántos números se ingresarán y mide sus inserciones.
        static void Agregar()
        {
            int cantidad = LeerEntero("¿Cuántos números deseas ingresar? ");

            if (cantidad <= 0)
            {
                Console.WriteLine("Ingresa una cantidad mayor que cero.");
                return;
            }

            TimeSpan tiempoTotal = TimeSpan.Zero;

            for (int i = 0; i < cantidad; i++)
            {
                int dato = LeerEntero("Ingresa el número " + (i + 1) + ": ");

                DateTime tiempo1 = DateTime.Now;
                lista.Agregar(dato);
                DateTime tiempo2 = DateTime.Now;

                tiempoTotal += tiempo2 - tiempo1;
            }

            Console.WriteLine("Se agregaron " + cantidad + " números.");
            MostrarTiempo(tiempoTotal);
        }
        // Muestra el tiempo medido con DateTime.
static void MostrarTiempo(TimeSpan tiempo)
        {
            double nanosegundos = tiempo.Ticks * 100.0;

            Console.WriteLine("Minutos: " + (int)tiempo.TotalMinutes);
            Console.WriteLine("Segundos: " + tiempo.Seconds);
            Console.WriteLine("Milisegundos: " + tiempo.Milliseconds);
            Console.WriteLine("Nanosegundos aproximados: " +
                nanosegundos.ToString("F0"));
        }

        // Pide un dato y una posición para insertarlo.
        static void Insertar()
        {
            int dato = LeerEntero("Dato que deseas insertar: ");
            int posicion = LeerEntero("Posición: ");

            lista.Insertar(dato, posicion);
            Console.WriteLine("Dato insertado correctamente.");
        }

        // Permite eliminar por posición o por valor.
        static void Eliminar()
        {
            Console.WriteLine("1. Eliminar por posición");
            Console.WriteLine("2. Eliminar por valor");

            int tipo = LeerEntero("Selecciona una opción: ");

            if (tipo == 1)
            {
                int posicion = LeerEntero("Posición que deseas eliminar: ");
                lista.Eliminar(posicion);
                Console.WriteLine("Elemento eliminado.");
            }
            else if (tipo == 2)
            {
                int dato = LeerEntero("Valor que deseas eliminar: ");

                if (lista.EliminarPorValor(dato))
                {
                    Console.WriteLine("Elemento eliminado.");
                }
                else
                {
                    Console.WriteLine("El valor no se encontró.");
                }
            }
            else
            {
                Console.WriteLine("Opción no válida.");
            }
        }

        // Cambia el dato que está en una posición.
        static void Cambiar()
        {
            int posicion = LeerEntero("Posición que deseas modificar: ");
            int dato = LeerEntero("Nuevo valor: ");

            lista.Cambiar(posicion, dato);
            Console.WriteLine("Dato modificado correctamente.");
        }

        // Llena la lista con números aleatorios.
        static void Llenar()
        {
            int cantidad = LeerEntero("Cantidad de números aleatorios: ");

            lista.Llenar(cantidad);

            Console.WriteLine("Lista llenada correctamente.");
            Console.WriteLine(lista);
        }

        // Busca la primera aparición del dato y mide el tiempo.
        static void BusquedaSecuencial()
        {
            int dato = LeerEntero("Número que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();
            int posicion = lista.BusquedaSecuencial(dato);
            reloj.Stop();

            if (posicion >= 0)
            {
                Console.WriteLine("Encontrado en la posición: " + posicion);
            }
            else
            {
                Console.WriteLine("El dato no fue encontrado.");
            }

            MostrarTiempo(reloj);
        }

        // Busca el dato, cuenta las comparaciones y mide el tiempo.
        static void BusquedaMejorada()
        {
            int dato = LeerEntero("Número que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();

            int comparaciones;
            int posicion = lista.BusquedaSecuencialMejorada(
                dato,
                out comparaciones);

            reloj.Stop();

            if (posicion >= 0)
            {
                Console.WriteLine("Encontrado en la posición: " + posicion);
            }
            else
            {
                Console.WriteLine("El dato no fue encontrado.");
            }

            Console.WriteLine("Comparaciones: " + comparaciones);
            MostrarTiempo(reloj);
        }

        // Muestra todas las posiciones donde aparece el dato.
        static void BuscarTodos()
        {
            int dato = LeerEntero("Número que deseas buscar: ");

            Stopwatch reloj = Stopwatch.StartNew();
            MiListaEnlazada posiciones = lista.BuscarTodos(dato);
            reloj.Stop();

            Console.WriteLine("Posiciones encontradas:");
            Console.WriteLine(posiciones);

            MostrarTiempo(reloj);
        }

        // Ejecuta el ordenamiento seleccionado y mide el tiempo.
        static void Ordenar(int tipo)
        {
            Stopwatch reloj = Stopwatch.StartNew();

            if (tipo == 1)
            {
                lista.OrdenarBurbuja();
                Console.WriteLine("Ordenamiento burbuja terminado.");
            }
            else if (tipo == 2)
            {
                lista.OrdenarSeleccion();
                Console.WriteLine("Ordenamiento por selección terminado.");
            }
            else
            {
                lista.OrdenarInsercion();
                Console.WriteLine("Ordenamiento por inserción terminado.");
            }

            reloj.Stop();

            Console.WriteLine("Lista ordenada:");
            Console.WriteLine(lista);

            MostrarTiempo(reloj);
        }
        // Obtiene los números pares y mide el tiempo.
        static void ObtenerPares()
        {
            Stopwatch reloj = Stopwatch.StartNew();
            MiListaEnlazada pares = lista.ObtenerPares();
            reloj.Stop();

            Console.WriteLine("Números pares:");
            Console.WriteLine(pares);
            MostrarTiempo(reloj);
        }

        // Obtiene los números primos y mide el tiempo.
        static void ObtenerPrimos()
        {
            Stopwatch reloj = Stopwatch.StartNew();
            MiListaEnlazada primos = lista.ObtenerPrimos();
            reloj.Stop();

            Console.WriteLine("Números primos:");
            Console.WriteLine(primos);
            MostrarTiempo(reloj);
        }

        // Muestra el tiempo medido.
        static void MostrarTiempo(Stopwatch reloj)
        {
            double nanosegundos =
                reloj.ElapsedTicks * (1000000000.0 / Stopwatch.Frequency);

            Console.WriteLine("\nTiempo de ejecución:");
            Console.WriteLine("Minutos: " +
                reloj.Elapsed.TotalMinutes.ToString("F6"));
            Console.WriteLine("Segundos: " +
                reloj.Elapsed.TotalSeconds.ToString("F6"));
            Console.WriteLine("Milisegundos: " +
                reloj.Elapsed.TotalMilliseconds.ToString("F6"));
            Console.WriteLine("Nanosegundos aproximados: " +
                nanosegundos.ToString("F0"));
        }
        // Prueba la carga con más de 500000 datos.
        static void PruebaCarga()
        {
            int cantidad = 500001;

            // DateTime y TimeSpan solo miden cuánto tarda el proceso.
            // Los datos se guardan y recorren mediante nodos enlazados;
            // no se utilizan arreglos ni colecciones.
            DateTime tiempo1 = DateTime.Now;

            lista.Llenar(cantidad);

            DateTime tiempo2 = DateTime.Now;
            TimeSpan restaTiempo = tiempo2 - tiempo1;

            Console.WriteLine("Datos cargados: " + lista.Cantidad);
            Console.WriteLine(
                "Tiempo transcurrido: " +
                ((int)restaTiempo.TotalMinutes) + " minutos, " +
                restaTiempo.Seconds + " segundos, " +
                restaTiempo.Milliseconds + " milisegundos");

            // Un Tick equivale a 100 nanosegundos.
            Console.WriteLine(
                "Nanosegundos aproximados: " +
                (restaTiempo.Ticks * 100));
        }

    }
}

