using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using PARCIAL2.P3.Domain;
using PARCIAL2.P3.Data;
using PARCIAL2.P3.Presentation;

namespace PARCIAL2.P3
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE INSPECCIÓN DE DRONES ===");

            
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            string connectionString = config.GetConnectionString("PostgreSQLConnection")
                ?? throw new InvalidOperationException("La conexión no está configurada en appsettings.json.");

            
            AccesoPostgres db = new AccesoPostgres(connectionString);
            try 
            {
                db.InicializarTablasAutomatico();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar las tablas en Docker: {ex.Message}");
                return;
            }

           
            Console.Write("Ingrese la dimensión de la isla (N >= 1): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n < 1)
            {
                Console.WriteLine("Error: El tamaño ingresado es inválido.");
                return;
            }

            Console.Write($"Ingrese posición X de despegue [0, {n - 1}]: ");
            if (!int.TryParse(Console.ReadLine(), out int despegueX) || despegueX < 0 || despegueX >= n)
            {
                Console.WriteLine("Error: Coordenada X fuera de rango.");
                return;
            }

            Console.Write($"Ingrese posición Y de despegue [0, {n - 1}]: ");
            if (!int.TryParse(Console.ReadLine(), out int despegueY) || despegueY < 0 || despegueY >= n)
            {
                Console.WriteLine("Error: Coordenada Y fuera de rango.");
                return;
            }

            SimuladorVuelo simulador = new SimuladorVuelo(n);
            bool exito = simulador.Resolver(despegueX, despegueY);

            
            InterfazConsola.DibujarMatriz(simulador.Matriz, n);

            
            if (exito)
            {
                Console.WriteLine("\n>> ¡Éxito! El dron completó la trayectoria sobre la isla alcanzable.");
                try
                {
                    int masterId = db.GuardarSimulacion(n, despegueX, despegueY, simulador.SecuenciaCompleta);
                    Console.WriteLine($"\n>> Registro guardado en Docker con Master ID: {masterId}");

                    
                    List<string> reporte = db.ObtenerUltimos5PasosReconstruidos(masterId);
                    
                    Console.WriteLine("\n==================================================");
                    Console.WriteLine("REPORTE INVERSO (ÚLTIMOS 5 PASOS RECONSTRUIDOS)");
                    Console.WriteLine("==================================================");

                    int idx = 0;
                    while (idx < reporte.Count) 
                    {
                        Console.WriteLine(reporte[idx]);
                        idx++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError crítico de base de datos: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("\n>> OPERACIÓN FALLIDA: No hay un camino continuo para cubrir la isla accesible.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}