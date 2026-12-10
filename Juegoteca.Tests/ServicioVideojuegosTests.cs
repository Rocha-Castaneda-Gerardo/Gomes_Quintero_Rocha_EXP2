using System;
using Xunit;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;

namespace Juegoteca.Tests
{
    public class ServicioVideojuegosTests
    {
        private readonly GestorVideojuegos _gestor;
        private readonly ExportadorPrueba _exportador;
        private readonly ServicioVideojuegos _servicio;

        public ServicioVideojuegosTests()
        {
            _gestor = DatosPrueba.GestorPoblado();
            _exportador = new ExportadorPrueba();
            _servicio = new ServicioVideojuegos(_gestor, _exportador);
        }

        [Fact]
        public void Constructor_DependenciasValidas_AsignaPropiedadesYListaVacia()
        {
            Assert.Same(_gestor, _servicio.Gestor);
            Assert.Same(_exportador, _servicio.Exportador);
            Assert.NotNull(_servicio.Usuarios);
            Assert.Empty(_servicio.Usuarios);
        }

        [Fact]
        public void Constructor_DependenciaNula_LanzaArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new ServicioVideojuegos(null!, _exportador));
            Assert.Throws<ArgumentNullException>(() => new ServicioVideojuegos(_gestor, null!));
        }

        [Fact]
        public void RegistrarUsuario_NombreValido_AgregaUsuarioYActualizaConteo()
        {
            Assert.Equal(0, _servicio.ContarUsuarios());

            var usuario = _servicio.RegistrarUsuario("Ana");

            Assert.Equal("Ana", usuario.Nombre);
            Assert.Contains(usuario, _servicio.Usuarios);
            Assert.Equal(1, _servicio.ContarUsuarios());
        }

        [Fact]
        public void BuscarUsuario_ExistenteIgnorandoMayusculasYNoRegistrado_RetornaEsperado()
        {
            _servicio.RegistrarUsuario("Ana");

            var encontrado = _servicio.BuscarUsuario("ANA");
            var noEncontrado = _servicio.BuscarUsuario("Desconocido");

            Assert.NotNull(encontrado);
            Assert.Equal("Ana", encontrado!.Nombre);
            Assert.Null(noEncontrado);
        }

        [Fact]
        public void EliminarUsuario_ExistenteYNoExistente_RetornaResultadoYActualizaConteo()
        {
            _servicio.RegistrarUsuario("Ana");

            Assert.True(_servicio.EliminarUsuario("Ana"));
            Assert.Equal(0, _servicio.ContarUsuarios());
            Assert.False(_servicio.EliminarUsuario("Ana"));
        }

        [Theory]
        [InlineData("quick")]
        [InlineData("merge")]
        public void OrdenarCatalogo_AlgoritmoValido_DejaTetrisPrimero(string algoritmo)
        {
            _servicio.OrdenarCatalogo(algoritmo);

            Assert.Equal("Tetris", _servicio.Gestor.JuegosDisponibles[0].Titulo);
        }

        [Fact]
        public void OrdenarCatalogo_AlgoritmoDesconocido_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _servicio.OrdenarCatalogo("burbuja"));
        }

        [Fact]
        public void OrdenarColeccionYCalcularHoras_DosJuegos_OrdenaYRetornaSumaCorrecta()
        {
            var usuario = _servicio.RegistrarUsuario("Ana");
            usuario.CrearColeccion("Favoritos");
            usuario.AgregarJuegoAColeccion("Favoritos", new Videojuego("Hades", "Supergiant", 25));
            usuario.AgregarJuegoAColeccion("Favoritos", new Videojuego("Celeste", "Maddy Makes Games", 8));

            int totalHoras = _servicio.OrdenarColeccionYCalcularHoras(usuario, "Favoritos");

            Assert.Equal(33, totalHoras);
            Assert.Equal("Celeste", usuario.ObtenerColeccion("Favoritos")[0].Titulo);
        }

        [Fact]
        public void ExportarColecciones_ConExportadorPrueba_LlamaExportarATxtUnaVez()
        {
            var usuario = DatosPrueba.UsuarioConColecciones();
            string ruta = "mis_colecciones.txt";

            _servicio.ExportarColecciones(usuario, ruta);

            Assert.Equal(1, _exportador.VecesLlamado);
            Assert.Same(usuario, _exportador.UltimoUsuario);
            Assert.Equal(ruta, _exportador.UltimaRuta);
        }
    }
}