using System.Collections.Generic;

namespace Biblioteca.Dominio
{
    /// <summary>
    ///  Composite
    /// </summary>
    public class EvaluadorCompuesto : IEvaluador
    {
        private readonly List<IEvaluador> evaluadores = new List<IEvaluador>();

        /// <summary>
        /// Suma una condición para el prestamo
        /// </summary>

        public void Agregar(IEvaluador evaluador)
        {
            evaluadores.Add(evaluador);
        }

        /// <summary>
        /// Evalúa todas las condiciones
        /// </summary>
   
        public bool Evaluar(Solicitud solicitud)
        {
            foreach (IEvaluador evaluador in evaluadores)
            {
                if (!evaluador.Evaluar(solicitud))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
