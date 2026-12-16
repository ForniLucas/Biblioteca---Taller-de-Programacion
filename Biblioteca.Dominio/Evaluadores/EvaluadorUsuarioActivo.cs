namespace Biblioteca.Dominio
{
    /// <summary>
    /// Condición: el usuario no puede estar dado de baja.
    /// </summary>
    public class EvaluadorUsuarioActivo : IEvaluador
    {
        /// <summary>
        /// Decide si la solicitud cumple la condición.
        /// </summary>

        public bool Evaluar(Solicitud solicitud)
        {
            return solicitud.Usuario.Activo;
        }
    }
}
