namespace Biblioteca.Dominio
{
    /// <summary>
    /// Una condición que tiene que cumplirse para prestar.
    /// </summary>
    public interface IEvaluador
    {
        /// <summary>
        /// Decide si la solicitud cumple la condición.
        /// </summary>
 
        bool Evaluar(Solicitud solicitud);
    }
}
