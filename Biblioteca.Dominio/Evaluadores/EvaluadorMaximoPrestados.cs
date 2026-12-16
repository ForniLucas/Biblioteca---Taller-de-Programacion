namespace Biblioteca.Dominio
{
    /// <summary>
    /// Condición: el usuario no puede tener más de 3 préstamos a la vez.
    /// </summary>
    public class EvaluadorMaximoPrestados : IEvaluador
    {
        private readonly int maximo = 3;

        /// <summary>
        /// Decide si el usuario puede llevarse un ejemplar más.
        /// </summary>
      
        public bool Evaluar(Solicitud solicitud)
        {
            return solicitud.PrestamosActivos.Length < maximo;
        }
    }
}
