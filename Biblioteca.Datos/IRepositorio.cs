using System.Collections.Generic;

namespace Biblioteca.Datos
{
    /// <summary>
    /// Operaciones repositorio
    /// </summary>
  

    public interface IRepositorio<T> where T : class
    {
        /// <summary>
        /// Busca una entidad por su id, con los datos relacionados que hacen falta para usarla.
        /// </summary>

        T Obtener(int id);

        /// <summary>
        /// Trae todas las entidades del tipo.
        /// </summary>
      
        List<T> ObtenerTodos();

        /// <summary>
        /// Agrega una entidad nueva. 
        /// </summary>
      
        void Agregar(T entidad);

        /// <summary>
        /// Elimina la entidad de la db.
        /// </summary>
        
        void Baja(T entidad);
    }
}
