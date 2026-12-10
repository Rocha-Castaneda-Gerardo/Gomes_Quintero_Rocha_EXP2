using System;
using System.IO;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;

var gestor = new GestorVideojuegos();
var exportador = new ExportadorTxt();
var servicio = new ServicioVideojuegos(gestor, exportador);

gestor.AgregarJuego(new Videojuego("Celeste", "Maddy Makes Games", 8));
gestor.AgregarJuego(new Videojuego("Hollow Knight", "Team Cherry", 40));
gestor.AgregarJuego(new Videojuego("Minecraft", "Mojang", 100));
gestor.AgregarJuego(new Videojuego("Tetris", "Pajitnov", 5));
gestor.AgregarJuego(new Videojuego("Portal 2", "Valve", 10));
gestor.AgregarJuego(new Videojuego("Stardew Valley", "ConcernedApe", 60));
gestor.AgregarJuego(new Videojuego("Hades", "Supergiant", 25));
gestor.AgregarJuego(new Videojuego("Zelda: BOTW", "Nintendo", 120));

Console.WriteLine("Bienvenido al Sistema de Gestión de Videojuegos\n");
Console.WriteLine("REGISTRO DE USUARIO");

Usuario? usuario = null;
while (usuario == null)
{
    Console.Write("Ingrese su nombre de usuario: ");
    try
    {
        usuario = servicio.RegistrarUsuario(Console.ReadLine() ?? "");
        Console.WriteLine($"Usuario '{usuario.Nombre}' registrado. ¡Bienvenido/a, {usuario.Nombre}!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

string coleccionActual = "";
while (string.IsNullOrWhiteSpace(coleccionActual))
{
    Console.Write("Nombre de su primera colección: ");
    string entrada = (Console.ReadLine() ?? "").Trim();
    try
    {
        usuario.CrearColeccion(entrada);
        coleccionActual = entrada;
        Console.WriteLine($"Colección '{coleccionActual}' creada exitosamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

bool salir = false;
while (!salir)
{
    int cantidadActual = usuario.ObtenerColeccion(coleccionActual).Count;
    Console.WriteLine("\nMENÚ PRINCIPAL");
    Console.WriteLine($"Colección actual: '{coleccionActual}' ({cantidadActual} juegos)");
    Console.WriteLine("1. Mostrar juegos disponibles");
    Console.WriteLine("2. Ordenar colección (QuickSort o MergeSort)");
    Console.WriteLine("3. Búsqueda binaria en catálogo");
    Console.WriteLine("4. Crear nueva colección");
    Console.WriteLine("5. Cambiar de colección actual");
    Console.WriteLine("6. Ver mis colecciones");
    Console.WriteLine("7. Exportar mis colecciones a .txt");
    Console.WriteLine("8. Salir");
    Console.Write("Seleccione una opción: ");

    if (!int.TryParse(Console.ReadLine(), out int opcion))
    {
        Console.WriteLine("Opción inválida. Ingrese un número del 1 al 8.");
        continue;
    }

    try
    {
        switch (opcion)
        {
            case 1:
                Console.WriteLine("\n--- Catálogo disponible ---");
                for (int i = 0; i < gestor.JuegosDisponibles.Count; i++)
                    Console.WriteLine($"{i + 1}. {gestor.JuegosDisponibles[i]}");

                Console.Write($"Seleccione el número de juego para agregar a '{coleccionActual}' (0 para volver): ");
                if (int.TryParse(Console.ReadLine(), out int sel) && sel >= 1 && sel <= gestor.JuegosDisponibles.Count)
                {
                    var elegido = gestor.JuegosDisponibles[sel - 1];
                    usuario.AgregarJuegoAColeccion(coleccionActual, elegido);
                    Console.WriteLine($"'{elegido.Titulo}' agregado a '{coleccionActual}'.");
                }
                break;

            case 2:
                Console.Write("Elija algoritmo (1 = QuickSort, 2 = MergeSort): ");
                string? algOpcion = Console.ReadLine();
                string algoritmo = algOpcion == "2" ? "merge" : "quick";

                int totalHoras = servicio.OrdenarColeccionYCalcularHoras(usuario, coleccionActual, algoritmo);
                Console.WriteLine($"\nColección '{coleccionActual}' ordenada ({algoritmo}):");
                foreach (var j in usuario.ObtenerColeccion(coleccionActual))
                    Console.WriteLine($"  - {j}");
                Console.WriteLine($"Total de horas de juego en '{coleccionActual}': {totalHoras} h");
                break;

            case 3:
                Console.Write("Ingrese el título a buscar: ");
                string titulo = Console.ReadLine() ?? "";
                int indiceBin = gestor.BusquedaBinaria(titulo);

                if (indiceBin >= 0)
                {
                    var coincidencias = gestor.BuscarPorTitulo(titulo);
                    Console.WriteLine($"Coincidencias encontradas (índice binario: {indiceBin}):");
                    for (int i = 0; i < coincidencias.Count; i++)
                        Console.WriteLine($"{i + 1}. {coincidencias[i]}");

                    Console.Write("Ingrese el índice del juego para agregar a la colección actual (0 para cancelar): ");
                    if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 1 && idx <= coincidencias.Count)
                    {
                        usuario.AgregarJuegoAColeccion(coleccionActual, coincidencias[idx - 1]);
                        Console.WriteLine($"'{coincidencias[idx - 1].Titulo}' agregado a '{coleccionActual}'.");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontraron coincidencias en el catálogo.");
                }
                break;

            case 4:
                Console.Write("Nombre de la nueva colección: ");
                string nuevaCol = (Console.ReadLine() ?? "").Trim();
                usuario.CrearColeccion(nuevaCol);
                Console.WriteLine($"Colección '{nuevaCol}' creada exitosamente.");
                break;

            case 5:
                Console.WriteLine("\nTus colecciones:");
                foreach (var clave in usuario.Colecciones.Keys)
                    Console.WriteLine($"  - {clave} ({usuario.Colecciones[clave].Count} juegos)");

                Console.Write("Nombre de la colección a seleccionar: ");
                string destino = (Console.ReadLine() ?? "").Trim();
                if (usuario.Colecciones.ContainsKey(destino))
                {
                    coleccionActual = destino;
                    Console.WriteLine($"Colección actual cambiada a '{coleccionActual}'.");
                }
                else
                {
                    Console.WriteLine($"La colección '{destino}' no existe.");
                }
                break;

            case 6:
                usuario.MostrarColecciones();
                break;

            case 7:
                Console.Write("Ruta o nombre del archivo (Enter para 'colecciones.txt'): ");
                string? ruta = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ruta)) ruta = "colecciones.txt";
                servicio.ExportarColecciones(usuario, ruta);
                Console.WriteLine($"Colecciones exportadas en: {Path.GetFullPath(ruta)}");
                break;

            case 8:
                salir = true;
                Console.WriteLine("¡Hasta pronto!");
                break;

            default:
                Console.WriteLine("Opción no válida. Elija del 1 al 8.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}
