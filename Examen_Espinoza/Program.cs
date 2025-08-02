using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Examen_Espinoza.Clases;

namespace Examen_Espinoza
{
    class Program
    {
        static List<Avion> listaAviones = new List<Avion>();
        static List<Aeropuerto> listaAeropuertos = new List<Aeropuerto>();

        const string rutaAviones = "aviones.json";
        const string rutaAeropuertos = "aeropuertos.json";

        static void Main(string[] args)
        {
            CargarDatos();

            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== Menú Principal ===");
                Console.WriteLine("1. Gestión de Aviones");
                Console.WriteLine("2. Gestión de Aeropuertos");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MenuAviones(); break;
                    case "2": MenuAeropuertos(); break;
                    case "0": salir = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void MenuAviones()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== Menú de Aviones ===");
                Console.WriteLine("a. Crear Avión");
                Console.WriteLine("b. Consultar todos los Aviones");
                Console.WriteLine("c. Consultar Avión por ID");
                Console.WriteLine("d. Modificar Avión");
                Console.WriteLine("e. Eliminar Avión");
                Console.WriteLine("x. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine()?.ToLower();

                switch (opcion)
                {
                    case "a": CrearAvion(); break;
                    case "b": MostrarAviones(); break;
                    case "c": ConsultarAvionPorId(); break;
                    case "d": ModificarAvion(); break;
                    case "e": EliminarAvion(); break;
                    case "x": volver = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (!volver)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void MenuAeropuertos()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("=== Menú de Aeropuertos ===");
                Console.WriteLine("a. Crear Aeropuerto");
                Console.WriteLine("b. Consultar todos los Aeropuertos");
                Console.WriteLine("c. Consultar Aeropuerto por ID");
                Console.WriteLine("d. Modificar Aeropuerto");
                Console.WriteLine("e. Eliminar Aeropuerto");
                Console.WriteLine("x. Volver al menú principal");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine()?.ToLower();

                switch (opcion)
                {
                    case "a": CrearAeropuerto(); break;
                    case "b": MostrarAeropuertos(); break;
                    case "c": ConsultarAeropuertoPorId(); break;
                    case "d": ModificarAeropuerto(); break;
                    case "e": EliminarAeropuerto(); break;
                    case "x": volver = true; break;
                    default: Console.WriteLine("Opción inválida."); break;
                }

                if (!volver)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void CargarDatos()
        {
            if (File.Exists(rutaAviones))
            {
                string jsonAviones = File.ReadAllText(rutaAviones);
                listaAviones = JsonSerializer.Deserialize<List<Avion>>(jsonAviones) ?? new List<Avion>();
            }

            if (File.Exists(rutaAeropuertos))
            {
                string jsonAeropuertos = File.ReadAllText(rutaAeropuertos);
                listaAeropuertos = JsonSerializer.Deserialize<List<Aeropuerto>>(jsonAeropuertos) ?? new List<Aeropuerto>();
            }
        }

        static void GuardarDatos()
        {
            string jsonAviones = JsonSerializer.Serialize(listaAviones, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaAviones, jsonAviones);

            string jsonAeropuertos = JsonSerializer.Serialize(listaAeropuertos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaAeropuertos, jsonAeropuertos);
        }

        static void CrearAvion()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();
            Console.Write("Capacidad: ");
            int capacidad = int.Parse(Console.ReadLine());

            listaAviones.Add(new Avion(id, modelo, capacidad));
            GuardarDatos();
            Console.WriteLine(" Avión creado.");
        }

        static void MostrarAviones()
        {
            Console.WriteLine("--- Lista de Aviones ---");
            if (listaAviones.Count == 0)
                Console.WriteLine("No hay aviones registrados.");
            else
                foreach (var avion in listaAviones)
                    Console.WriteLine($"ID: {avion.Id}, Modelo: {avion.Modelo}, Capacidad: {avion.Capacidad}");
        }

        static void ConsultarAvionPorId()
        {
            Console.Write("Ingrese ID: ");
            int id = int.Parse(Console.ReadLine());
            var avion = listaAviones.Find(a => a.Id == id);
            if (avion != null)
                Console.WriteLine($"Modelo: {avion.Modelo}, Capacidad: {avion.Capacidad}");
            else
                Console.WriteLine(" Avión no encontrado.");
        }

        static void ModificarAvion()
        {
            Console.Write("ID del avión a modificar: ");
            int id = int.Parse(Console.ReadLine());
            var avion = listaAviones.Find(a => a.Id == id);
            if (avion != null)
            {
                Console.Write("Nuevo modelo: ");
                avion.Modelo = Console.ReadLine();
                Console.Write("Nueva capacidad: ");
                avion.Capacidad = int.Parse(Console.ReadLine());
                GuardarDatos();
                Console.WriteLine(" Avión modificado.");
            }
            else
                Console.WriteLine(" Avión no encontrado.");
        }

        static void EliminarAvion()
        {
            Console.Write("ID del avión a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            var avion = listaAviones.Find(a => a.Id == id);
            if (avion != null)
            {
                listaAviones.Remove(avion);
                GuardarDatos();
                Console.WriteLine(" Avión eliminado.");
            }
            else
                Console.WriteLine("❌ Avión no encontrado.");
        }

        static void CrearAeropuerto()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Ciudad: ");
            string ciudad = Console.ReadLine();

            listaAeropuertos.Add(new Aeropuerto(id, nombre, ciudad));
            GuardarDatos();
            Console.WriteLine(" Aeropuerto creado.");
        }

        static void MostrarAeropuertos()
        {
            Console.WriteLine("--- Lista de Aeropuertos ---");
            if (listaAeropuertos.Count == 0)
                Console.WriteLine("No hay aeropuertos registrados.");
            else
                foreach (var aeropuerto in listaAeropuertos)
                    Console.WriteLine($"ID: {aeropuerto.Id}, Nombre: {aeropuerto.Nombre}, Ciudad: {aeropuerto.Ciudad}");
        }

        static void ConsultarAeropuertoPorId()
        {
            Console.Write("Ingrese ID: ");
            int id = int.Parse(Console.ReadLine());
            var aeropuerto = listaAeropuertos.Find(a => a.Id == id);
            if (aeropuerto != null)
                Console.WriteLine($"Nombre: {aeropuerto.Nombre}, Ciudad: {aeropuerto.Ciudad}");
            else
                Console.WriteLine(" Aeropuerto no encontrado.");
        }

        static void ModificarAeropuerto()
        {
            Console.Write("ID del aeropuerto a modificar: ");
            int id = int.Parse(Console.ReadLine());
            var aeropuerto = listaAeropuertos.Find(a => a.Id == id);
            if (aeropuerto != null)
            {
                Console.Write("Nuevo nombre: ");
                aeropuerto.Nombre = Console.ReadLine();
                Console.Write("Nueva ciudad: ");
                aeropuerto.Ciudad = Console.ReadLine();
                GuardarDatos();
                Console.WriteLine(" Aeropuerto modificado.");
            }
            else
                Console.WriteLine(" Aeropuerto no encontrado.");
        }

        static void EliminarAeropuerto()
        {
            Console.Write("ID del aeropuerto a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            var aeropuerto = listaAeropuertos.Find(a => a.Id == id);
            if (aeropuerto != null)
            {
                listaAeropuertos.Remove(aeropuerto);
                GuardarDatos();
                Console.WriteLine(" Aeropuerto eliminado.");
            }
            else
            {
                Console.WriteLine(" Aeropuerto no encontrado.");
            }
        }
    }
}
