using System;
using Biblioteca.Dominio;

namespace Biblioteca.Datos
{
    /// <summary>
    /// Acceso a los préstamos.
    /// </summary>
    public interface IRepositorioPrestamo : IRepositorio<Prestamo>
    {
        /// <summary>
        /// Busca préstamos sin devolver por nombre o apellido del usuario, o por título del libro.
        /// </summary>
    
        Prestamo[] ObtenerActivos(string texto);

        /// <summary>
        /// Trae los préstamos sin devolver de un usuario.
        /// </summary>

        Prestamo[] ObtenerActivosDe(int lectorId);

        /// <summary>
        /// Trae los préstamos sin devolver que vencen entre dos fechas, ambas incluidas.
        /// </summary>
 
        Prestamo[] ObtenerQueVencenEntre(DateTime desde, DateTime hasta);

        /// <summary>
        /// Trae los préstamos sin devolver que vencen hasta <paramref name="fechaLimite"/> y todavía
        /// no tienen un aviso enviado con éxito. Los que tuvieron un error se vuelven a traer.
        /// </summary>

        Prestamo[] ObtenerPendientesDeAviso(DateTime fechaLimite);
    }
}
