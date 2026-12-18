using System;
using Biblioteca.Dominio;
using Xunit;

namespace Biblioteca.PruebasUnitarias
{
    public class PruebasCalendario
    {
        private readonly Calendario calendario = new Calendario();

        [Theory]
        [InlineData("2026-12-04", 1, "2026-12-07")]
        [InlineData("2026-12-07", 5, "2026-12-14")]
        [InlineData("2026-12-05", 1, "2026-12-07")]
        public void DiasHabiles(string desde, int dias, string esperado)
        {
            Assert.Equal(DateTime.Parse(esperado), calendario.DiasHabiles(DateTime.Parse(desde), dias));
        }

        [Theory]
        [InlineData("2026-12-07", "2026-12-07", 0)]
        [InlineData("2026-12-04", "2026-12-07", 1)]
        [InlineData("2026-12-07", "2026-12-14", 5)]
        public void DiasHabilesEntre(string desde, string hasta, int esperado)
        {
            Assert.Equal(esperado, calendario.DiasHabilesEntre(DateTime.Parse(desde), DateTime.Parse(hasta)));
        }
    }
}
