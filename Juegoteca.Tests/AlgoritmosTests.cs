using System.Collections.Generic;
using Xunit;
using Juegoteca.Tests.Datos;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Tests
{
    public class AlgoritmosTests
    {
        private readonly GestorVideojuegos _gestor;

        public AlgoritmosTests()
        {
            _gestor = DatosPrueba.GestorPoblado();
        }

        [Fact]
        public void QuickSort_CatalogoPoblado_OrdenaAscendentePorHorasJuego()
        {
            _gestor.QuickSort(_gestor.JuegosDisponibles);

            Assert.Equal("Tetris", _gestor.JuegosDisponibles[0].Titulo);
            Assert.Equal(5, _gestor.JuegosDisponibles[0].HorasJuego);
            Assert.Equal("Zelda: BOTW", _gestor.JuegosDisponibles[^1].Titulo);
            Assert.Equal(120, _gestor.JuegosDisponibles[^1].HorasJuego);
        }

        [Fact]
        public void MergeSort_CatalogoPoblado_RetornaNuevaListaOrdenadaSinModificarOriginal()
        {
            var primerTituloAntes = _gestor.JuegosDisponibles[0].Titulo;

            var nuevaLista = _gestor.MergeSort(_gestor.JuegosDisponibles);

            Assert.NotSame(_gestor.JuegosDisponibles, nuevaLista);
            Assert.Equal(5, nuevaLista[0].HorasJuego);
            Assert.Equal(120, nuevaLista[^1].HorasJuego);
            Assert.Equal(primerTituloAntes, _gestor.JuegosDisponibles[0].Titulo);
        }

        [Fact]
        public void Ordenamiento_CasosLimite_VaciaUnElementoYHorasRepetidas()
        {
            var vacia = new List<Videojuego>();
            _gestor.QuickSort(vacia);
            Assert.Empty(vacia);
            Assert.Empty(_gestor.MergeSort(vacia));

            var uno = new List<Videojuego> { new Videojuego("Tetris", "Pajitnov", 5) };
            _gestor.QuickSort(uno);
            Assert.Single(uno);
            Assert.Single(_gestor.MergeSort(uno));

            var repetidos1 = new List<Videojuego>
            {
                new Videojuego("A", "E", 20),
                new Videojuego("B", "E", 10),
                new Videojuego("C", "E", 10)
            };
            var repetidos2 = new List<Videojuego>(repetidos1);

            _gestor.QuickSort(repetidos1);
            var mergeRep = _gestor.MergeSort(repetidos2);

            Assert.Equal(10, repetidos1[0].HorasJuego);
            Assert.Equal(10, repetidos1[1].HorasJuego);
            Assert.Equal(20, repetidos1[2].HorasJuego);

            Assert.Equal(10, mergeRep[0].HorasJuego);
            Assert.Equal(10, mergeRep[1].HorasJuego);
            Assert.Equal(20, mergeRep[2].HorasJuego);
        }

        [Theory]
        [InlineData("Hades")]
        [InlineData("PORTAL 2")]
        public void BusquedaBinaria_TituloExistente_RetornaIndiceValido(string titulo)
        {
            int indice = _gestor.BusquedaBinaria(titulo);
            Assert.True(indice >= 0);
        }

        [Fact]
        public void BusquedaBinaria_NoEncontradoYCatalogoVacio_RetornaMenosUno()
        {
            Assert.Equal(-1, _gestor.BusquedaBinaria("Juego Inexistente"));

            var gestorVacio = new GestorVideojuegos();
            Assert.Equal(-1, gestorVacio.BusquedaBinaria("Hades"));
        }

        [Fact]
        public void BusquedaBinaria_DespuesDeBuscar_NoAlteraCatalogoOriginal()
        {
            var primerTituloAntes = _gestor.JuegosDisponibles[0].Titulo;

            _gestor.BusquedaBinaria("Hades");

            Assert.Equal(primerTituloAntes, _gestor.JuegosDisponibles[0].Titulo);
        }
    }
}