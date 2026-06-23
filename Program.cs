using NetFeetch;
using System;
using System.Collections.Generic;

namespace NeetFetch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Descarga> descargas = new List<Descarga>();

            descargas.Add(new StreamingVideo(1000, 30));
            descargas.Add(new ArchivoComprimido(500, false));

            Console.WriteLine("Gestor de Descargas NetFetch");
            Console.WriteLine("");

            for (int ronda = 1; ronda <= 5; ronda++)
            {
                Console.WriteLine($"Ciclo {ronda}");

                foreach (Descarga descarga in descargas)
                {
                    Console.WriteLine(descarga.ActualizarProgreso(120));
                }

                Console.WriteLine();
            }

            Console.WriteLine("");
            Console.WriteLine("Fin de la simulación");

            Console.ReadKey();
        }
    }
}