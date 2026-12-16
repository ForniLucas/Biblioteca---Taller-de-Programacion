using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IUnidadDeTrabajo"/>
    /// </summary>
   
    public class UnidadDeTrabajo : IUnidadDeTrabajo
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea la unidad de trabajo conectada a PostgreSQL.
        /// </summary>
      
        public UnidadDeTrabajo(string cadenaConexion)
        {
            contexto = ContextoBiblioteca.CrearParaPostgreSql(cadenaConexion);
            Usuarios = new RepositorioUsuario(contexto);
            Libros = new RepositorioLibro(contexto);
            Ejemplares = new RepositorioEjemplar(contexto);
            Prestamos = new RepositorioPrestamo(contexto);
            Avisos = new RepositorioAviso(contexto);
        }

        /// <inheritdoc/>
        public IRepositorioUsuario Usuarios { get; }

        /// <inheritdoc/>
        public IRepositorioLibro Libros { get; }

        /// <inheritdoc/>
        public IRepositorioEjemplar Ejemplares { get; }

        /// <inheritdoc/>
        public IRepositorioPrestamo Prestamos { get; }

        /// <inheritdoc/>
        public IRepositorioAviso Avisos { get; }

        /// <summary>
        /// Guarda en la base todos los cambios pendientes, en una sola transacción.
        /// </summary>
        public void Completo()
        {
            contexto.SaveChanges();
        }
    }
}
