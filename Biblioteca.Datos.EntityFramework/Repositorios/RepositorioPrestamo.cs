using System;
using System.Collections.Generic;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IRepositorioPrestamo"/>. Los préstamos se
    /// traen con el usuario y con el ejemplar y su libro (<c>Include</c>).
    /// </summary>
    public class RepositorioPrestamo : IRepositorioPrestamo
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea el repositorio sobre el contexto de la unidad de trabajo.
        /// </summary>
        /// <param name="contexto">Contexto de Entity Framework, compartido por la unidad de trabajo.</param>
        public RepositorioPrestamo(DbContext contexto)
        {
            this.contexto = contexto;
        }

        /// <summary>Préstamos sin devolver, con el usuario y con el ejemplar y su libro.</summary>
        private IQueryable<Prestamo> Activos => contexto.Set<Prestamo>()
            .Include(p => p.Usuario)
            .Include(p => p.Ejemplar).ThenInclude(e => e.Libro)
            .Where(p => p.FechaDevolucion == null);

        /// <inheritdoc/>
        public Prestamo Obtener(int id)
        {
            return contexto.Set<Prestamo>()
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar).ThenInclude(e => e.Libro)
                .FirstOrDefault(p => p.Id == id);
        }

        /// <inheritdoc/>
        public List<Prestamo> ObtenerTodos()
        {
            return contexto.Set<Prestamo>()
                .Include(p => p.Usuario)
                .Include(p => p.Ejemplar).ThenInclude(e => e.Libro)
                .OrderByDescending(p => p.FechaInicio)
                .ToList();
        }

        /// <inheritdoc/>
        public void Agregar(Prestamo entidad)
        {
            contexto.Set<Prestamo>().Add(entidad);
        }

        /// <inheritdoc/>
        public void Baja(Prestamo entidad)
        {
            contexto.Set<Prestamo>().Remove(entidad);
        }

        /// <inheritdoc/>
        public List<Prestamo> ObtenerActivos(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return Activos
                .Where(p => p.Usuario.Nombre.ToLower().Contains(buscado)
                    || p.Usuario.Apellido.ToLower().Contains(buscado)
                    || p.Ejemplar.Libro.Titulo.ToLower().Contains(buscado))
                .OrderBy(p => p.FechaVencimiento)
                .ToList();
        }

        /// <inheritdoc/>
        public List<Prestamo> ObtenerActivosDe(int lectorId)
        {
            return Activos.Where(p => p.Usuario.Id == lectorId).ToList();
        }

        /// <inheritdoc/>
        public List<Prestamo> ObtenerQueVencenEntre(DateTime desde, DateTime hasta)
        {
            return Activos
                .Where(p => p.FechaVencimiento >= desde.Date && p.FechaVencimiento <= hasta.Date)
                .OrderBy(p => p.FechaVencimiento)
                .ToList();
        }

        /// <inheritdoc/>
        public List<Prestamo> ObtenerPendientesDeAviso(DateTime fechaLimite)
        {
            return Activos
                .Where(p => p.FechaVencimiento <= fechaLimite.Date)
                .Where(p => !contexto.Set<Aviso>().Any(a => a.Prestamo.Id == p.Id && a.Resultado == ResultadoEnvio.Enviada))
                .OrderBy(p => p.FechaVencimiento)
                .ToList();
        }
    }
}
