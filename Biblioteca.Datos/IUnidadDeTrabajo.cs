namespace Biblioteca.Datos
{
    /// <summary>
    /// patrón Unit of Work
    /// </summary>

    public interface IUnidadDeTrabajo
    {
        /// <summary>Usuarios, administradores y simples.</summary>
        IRepositorioUsuario Usuarios { get; }

        /// <summary>Libros </summary>
        IRepositorioLibro Libros { get; }

        /// <summary>Ejemplares de los libros.</summary>
        IRepositorioEjemplar Ejemplares { get; }

        /// <summary>Préstamos.</summary>
        IRepositorioPrestamo Prestamos { get; }

        /// <summary>Registro de avisos de vencimiento.</summary>
        IRepositorioAviso Avisos { get; }

        /// <summary>
        /// Guarda todos los cambios pendientes de una vez
        /// </summary>
        void Completo();
    }
}
