using System;
using System.Collections.Generic;
using Xunit;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Tests
{
    public class UsuarioTests
    {
        [Fact]
        public void Constructor_NombreValido_InicializaDiccionarioVacio()
        {
            var usuario = new Usuario("Gerardo");

            Assert.Equal("Gerardo", usuario.Nombre);
            Assert.NotNull(usuario.Colecciones);
            Assert.Empty(usuario.Colecciones);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Constructor_NombreInvalido_LanzaArgumentException(string? nombreInvalido)
        {
            Assert.Throws<ArgumentException>(() => new Usuario(nombreInvalido!));
        }

        [Fact]
        public void CrearColeccion_ColeccionNueva_AgregaAlDiccionarioConListaVacia()
        {
            var usuario = new Usuario("Fernando");
            usuario.CrearColeccion("Favoritos");

            Assert.True(usuario.Colecciones.ContainsKey("Favoritos"));
            Assert.Empty(usuario.Colecciones["Favoritos"]);
        }

        [Fact]
        public void CrearColeccion_ColeccionDuplicada_LanzaInvalidOperationException()
        {
            var usuario = new Usuario("Sebastián");
            usuario.CrearColeccion("Pendientes");

            Assert.Throws<InvalidOperationException>(() => usuario.CrearColeccion("Pendientes"));
        }

        [Fact]
        public void AgregarJuegoAColeccion_MismoJuegoDosVeces_SeAgregaUnaSolaVez()
        {
            var usuario = new Usuario("Gerardo");
            usuario.CrearColeccion("Completados");
            var juego = new Videojuego("Hollow Knight", "Team Cherry", 40);

            usuario.AgregarJuegoAColeccion("Completados", juego);
            usuario.AgregarJuegoAColeccion("Completados", juego);

            var coleccion = usuario.ObtenerColeccion("Completados");
            Assert.Single(coleccion);
            Assert.Contains(juego, coleccion);
        }

        [Fact]
        public void AgregarJuegoAColeccion_ColeccionNoExiste_LanzaKeyNotFoundException()
        {
            var usuario = new Usuario("Fernando");
            var juego = new Videojuego("Doom", "id Software", 15);

            Assert.Throws<KeyNotFoundException>(() => usuario.AgregarJuegoAColeccion("Inexistente", juego));
        }

        [Fact]
        public void ContarJuegos_DosColeccionesYUsuarioSinColecciones_RetornaTotalCorrecto()
        {
            var usuarioVacio = new Usuario("Ana");
            Assert.Equal(0, usuarioVacio.ContarJuegos());

            var usuario = new Usuario("Sebastián");
            usuario.CrearColeccion("RPG");
            usuario.CrearColeccion("Accion");
            usuario.AgregarJuegoAColeccion("RPG", new Videojuego("Hades", "Supergiant", 25));
            usuario.AgregarJuegoAColeccion("Accion", new Videojuego("Celeste", "Maddy Makes Games", 8));

            Assert.Equal(2, usuario.ContarJuegos());
        }

        [Fact]
        public void ObtenerYEliminarColeccion_ExistenteYRepetido_RetornaEsperado()
        {
            var usuario = new Usuario("Ana");
            usuario.CrearColeccion("Pendientes");
            var juego = new Videojuego("Celeste", "Maddy Makes Games", 8);
            usuario.AgregarJuegoAColeccion("Pendientes", juego);

            var lista = usuario.ObtenerColeccion("Pendientes");
            Assert.Single(lista);
            Assert.Contains(juego, lista);

            Assert.True(usuario.EliminarColeccion("Pendientes"));
            Assert.False(usuario.EliminarColeccion("Pendientes"));
        }

        [Fact]
        public void Colecciones_DosUsuariosDistintos_SonIndependientes()
        {
            var u1 = new Usuario("Ana");
            var u2 = new Usuario("Luis");

            u1.CrearColeccion("Favoritos");

            Assert.True(u1.Colecciones.ContainsKey("Favoritos"));
            Assert.False(u2.Colecciones.ContainsKey("Favoritos"));
        }
    }
}