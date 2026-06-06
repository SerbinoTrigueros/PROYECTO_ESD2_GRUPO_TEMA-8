using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaLogisticoGrafos
{
    // clase que representa la conexion entre ciudades (arista)
    public class Conexion
    {
        public string CiudadDestino { get; set; }
        public int Distancia { get; set; }
    }

    // clase principal del grafo
    public class Grafo
    {
        // diccionario donde la llave es la ciudad y el valor es la lista de sus conexiones
        public Dictionary<string, List<Conexion>> Adyacencia = new Dictionary<string, List<Conexion>>();

        public void AgregarCiudad(string nombre)
        {
            if (!Adyacencia.ContainsKey(nombre))
                Adyacencia[nombre] = new List<Conexion>();
        }

        public void AgregarRuta(string origen, string destino, int distancia)
        {
            // como es un grafo no dirigido, conectamos ambos sentidos
            Adyacencia[origen].Add(new Conexion { CiudadDestino = destino, Distancia = distancia });
            Adyacencia[destino].Add(new Conexion { CiudadDestino = origen, Distancia = distancia });
        }

        public void MostrarListaAdyacencia()
        {
            Console.WriteLine("\n========== LISTA DE ADYACENCIA (ESTRUCTURA DEL GRAFO) ==========");
            foreach (var nodo in Adyacencia)
            {
                Console.Write($"{nodo.Key.PadRight(15)} -> ");
                var conexiones = nodo.Value.Select(c => $"{c.CiudadDestino}({c.Distancia}km)");
                Console.WriteLine(string.Join(", ", conexiones));
            }
        }

        public void EjecutarVecinoMasCercano(string ciudadInicial)
        {
            HashSet<string> visitadas = new HashSet<string>();
            string actual = ciudadInicial;
            int distanciaTotal = 0;

            Console.WriteLine("\n========== RUTA OPTIMIZADA (VECINO MAS CERCANO) ==========");
            Console.Write(actual);
            visitadas.Add(actual);

            // el algoritmo corre hasta visitar todos los nodos
            while (visitadas.Count < Adyacencia.Count)
            {
                // buscamos la conexion con menor distancia que no haya sido visitada
                Conexion proxima = Adyacencia[actual]
                    .Where(c => !visitadas.Contains(c.CiudadDestino))
                    .OrderBy(c => c.Distancia)
                    .FirstOrDefault();

                if (proxima == null)
                {
                    Console.WriteLine("\n[aviso] no se pudo completar la ruta (grafo no conectado)");
                    break;
                }

                distanciaTotal += proxima.Distancia;
                visitadas.Add(proxima.CiudadDestino);
                Console.Write($" -> {proxima.CiudadDestino}");

                actual = proxima.CiudadDestino; // saltamos a la siguiente ciudad
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n\ndistancia total calculada: {distanciaTotal} km");
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Title = " Logistica de Grafos: Lista de Adyacencia ";

            Console.WriteLine("==============================================================");
            Console.WriteLine(" SISTEMA DE RUTAS LOGISTICAS USANDO LISTAS DE ADYACENCIA");
            Console.WriteLine("==============================================================");

            Grafo miGrafo = new Grafo();
            int n;

            do
            {
                Console.Write("\nIngrese la cantidad de ciudades: ");
            } while (!int.TryParse(Console.ReadLine(), out n) || n < 2);

            // registro de nombres
            string[] nombresCiudades = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Nombre de la ciudad {i + 1}: ");
                string nombre = Console.ReadLine();
                nombresCiudades[i] = nombre;
                miGrafo.AgregarCiudad(nombre);
            }

            // ingreso de distancias
            Console.WriteLine("\n========== REGISTRO DE DISTANCIAS ==========");
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int dist;
                    do
                    {
                        Console.Write($"Distancia de {nombresCiudades[i]} a {nombresCiudades[j]}: ");
                    } while (!int.TryParse(Console.ReadLine(), out dist) || dist < 0);

                    miGrafo.AgregarRuta(nombresCiudades[i], nombresCiudades[j], dist);
                }
            }

            // mostrar la estructura interna del grafo
            miGrafo.MostrarListaAdyacencia();

            // ejecutar el algoritmo iniciando siempre en la primera ciudad ingresada
            miGrafo.EjecutarVecinoMasCercano(nombresCiudades[0]);

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}