namespace Biblioteca.Dominio
{
    /// <summary>
    /// Condición: el ejemplar tiene que estar disponible.
    /// </summary>
    public class EvaluadorEjemplarDisponible : IEvaluador
    {
        /// <summary>
        /// Decide si la solicitud cumple la condición.
        /// </summary>
        public bool Evaluar(Solicitud solicitud)
        {
            return solicitud.Ejemplar.Estado == EstadoEjemplar.Disponible;
        }
    }
}
