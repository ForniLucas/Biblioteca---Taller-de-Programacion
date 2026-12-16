namespace Biblioteca.Dominio
{
    /// <summary>
    /// Usuario que recibe préstamos. 
    /// </summary>
    public class Simple : Usuario
    {
        /// <summary>Constructor </summary>
        private Simple()
        {
        }

        /// <summary>
        /// Crea un usuario simple activo, con puntaje 0.
        /// </summary>
    
        public Simple(string nombre, string apellido, string dni, string email, string telefono)
            : base(nombre, apellido, dni, email, telefono)
        {
            Puntaje = 0;
        }

        /// <summary>Puntaje acumulado por las devoluciones. Puede ser negativo.</summary>
        public int Puntaje { get; private set; }

        /// <summary>
        /// Modifica puntaje segun una devolucion de un prestamo
        /// </summary>
  
        public void ModificarPuntaje(int puntos)
        {
            Puntaje += puntos;
        }
    }
}
