using System;
using System.Collections.Generic;
using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Servicios
{
    public class ServicioVideojuegos
    {
        public IGestorVideojuegos Gestor { get; }
        public IExportador Exportador { get; }
        public List<Usuario> Usuarios { get; }

        public ServicioVideojuegos(IGestorVideojuegos gestor, IExportador exportador)
        {
            Gestor = gestor ?? throw new ArgumentNullException(nameof(gestor));
            Exportador = exportador ?? throw new ArgumentNullException(nameof(exportador));
            Usuarios = new List<Usuario>();
        }

        public Usuario RegistrarUsuario(string nombre)
        {
            var usuario = new Usuario(nombre);
            Usuarios.Add(usuario);
            return usuario;
        }

        public Usuario? BuscarUsuario(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return null;
            return Usuarios.Find(u => u.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public bool EliminarUsuario(string nombre)
        {
            var usuario = BuscarUsuario(nombre);
            if (usuario == null) return false;
            return Usuarios.Remove(usuario);
        }

        public int ContarUsuarios()
        {
            return Usuarios.Count;
        }

        public void OrdenarCatalogo(string algoritmo)
        {
            if (string.Equals(algoritmo, "quick", StringComparison.OrdinalIgnoreCase))
            {
                Gestor.QuickSort(Gestor.JuegosDisponibles);
                Console.WriteLine("Catálogo ordenado correctamente con QuickSort.");
            }
            else if (string.Equals(algoritmo, "merge", StringComparison.OrdinalIgnoreCase))
            {
                var ordenada = Gestor.MergeSort(Gestor.JuegosDisponibles);
                Gestor.JuegosDisponibles.Clear();
                Gestor.JuegosDisponibles.AddRange(ordenada);
                Console.WriteLine("Catálogo ordenado correctamente con MergeSort.");
            }
            else
            {
                throw new ArgumentException($"Algoritmo '{algoritmo}' no reconocido. Use 'quick' o 'merge'.", nameof(algoritmo));
            }
        }

        public int OrdenarColeccionYCalcularHoras(Usuario usuario, string nombreColeccion, string algoritmo = "quick")
        {
            if (usuario == null) throw new ArgumentNullException(nameof(usuario));

            var coleccion = usuario.ObtenerColeccion(nombreColeccion);

            if (string.Equals(algoritmo, "quick", StringComparison.OrdinalIgnoreCase))
            {
                Gestor.QuickSort(coleccion);
            }
            else if (string.Equals(algoritmo, "merge", StringComparison.OrdinalIgnoreCase))
            {
                var ordenada = Gestor.MergeSort(coleccion);
                coleccion.Clear();
                coleccion.AddRange(ordenada);
            }
            else
            {
                throw new ArgumentException($"Algoritmo '{algoritmo}' no reconocido.", nameof(algoritmo));
            }

            int totalHoras = 0;
            foreach (var juego in coleccion)
                totalHoras += juego.HorasJuego;

            return totalHoras;
        }

        public void ExportarColecciones(Usuario usuario, string ruta)
        {
            Exportador.ExportarATxt(usuario, ruta);
        }
    }
}