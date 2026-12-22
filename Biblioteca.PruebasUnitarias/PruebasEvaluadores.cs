using System;
using System.Collections.Generic;
using Biblioteca.Dominio;
using Xunit;

namespace Biblioteca.PruebasUnitarias
{
    public class PruebasEvaluadores
    {
        private readonly DateTime hoy = new DateTime(2026, 12, 7);
        private readonly EvaluadorCompuesto evaluador = new EvaluadorCompuesto();
        private readonly Simple usuario = new Simple("Luciana", "Galli", "41000000", "lucianagalli@gmail.com", "1500000000");
        private readonly Solicitud solicitud;

        public PruebasEvaluadores()
        {
            evaluador.Agregar(new EvaluadorEjemplarDisponible());
            evaluador.Agregar(new EvaluadorUsuarioActivo());
            evaluador.Agregar(new EvaluadorPrestamosVencidos());
            evaluador.Agregar(new EvaluadorMaximoPrestados());

            solicitud = new Solicitud
            {
                Ejemplar = NuevoEjemplar(),
                Usuario = usuario,
                Fecha = hoy,
                PrestamosActivos = new List<Prestamo> { PrestamoAlDia(), PrestamoAlDia() }
            };
        }

        [Fact]
        public void SePuedePrestarConTodoEnRegla()
        {
            Assert.True(evaluador.Evaluar(solicitud));
        }

        [Fact]
        public void NoSiElEjemplarEstaPrestado()
        {
            solicitud.Ejemplar.Prestar();
            Assert.False(evaluador.Evaluar(solicitud));
        }

        [Fact]
        public void NoSiElUsuarioEstaDadoDeBaja()
        {
            usuario.Baja();
            Assert.False(evaluador.Evaluar(solicitud));
        }

        [Fact]
        public void NoSiTieneUnPrestamoVencido()
        {
            solicitud.PrestamosActivos = new List<Prestamo> { PrestamoAlDia(), PrestamoVencido() };
            Assert.False(evaluador.Evaluar(solicitud));
        }

        [Fact]
        public void NoSiYaTieneTresPrestamos()
        {
            solicitud.PrestamosActivos = new List<Prestamo> { PrestamoAlDia(), PrestamoAlDia(), PrestamoAlDia() };
            Assert.False(evaluador.Evaluar(solicitud));
        }

        private Ejemplar NuevoEjemplar()
        {
            return new Ejemplar(new Libro("aaaa", "1", "aaaaa", "aaaaaa", 1999, "aaaaa", "aaaaaaa"));
        }

        private Prestamo PrestamoAlDia()
        {
            return new Prestamo(usuario, NuevoEjemplar(), hoy, hoy.AddDays(3));
        }

        private Prestamo PrestamoVencido()
        {
            return new Prestamo(usuario, NuevoEjemplar(), hoy.AddDays(-10), hoy.AddDays(-1));
        }
    }
}
