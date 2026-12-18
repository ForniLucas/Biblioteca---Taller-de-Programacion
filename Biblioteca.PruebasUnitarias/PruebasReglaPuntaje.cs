using Biblioteca.Dominio;
using Xunit;

namespace Biblioteca.PruebasUnitarias
{
    public class PruebasReglaPuntaje
    {
        private readonly ReglaPuntaje regla = new ReglaPuntaje();

        [Theory]
        [InlineData(0, 5)]
        [InlineData(12, 7)]
        [InlineData(100, 15)]
        [InlineData(-8, 5)]
        public void CalcularCantidadDias(int puntaje, int esperado)
        {
            Assert.Equal(esperado, regla.CalcularCantidadDias(puntaje));
        }

        [Theory]
        [InlineData(0, true, 5)]
        [InlineData(0, false, -10)]
        [InlineData(3, true, -6)]
        [InlineData(3, false, -16)]
        public void CalcularPuntos(int diasMora, bool buenEstado, int esperado)
        {
            Assert.Equal(esperado, regla.CalcularPuntos(diasMora, buenEstado));
        }
    }
}
