namespace Biblioteca.Dominio
{
    /// <summary>
    /// Situación de una copia física <see cref="Disponible"/>.
    /// </summary>
    public enum EstadoEjemplar
    {
       
        /// <summary>Se puede prestar.</summary>
        Disponible,

        
        /// <summary>Lo tiene un usuario.</summary>
        Prestado,

        
        /// <summary>Se devolvió dañado.</summary>
        MalEstado,

       
        /// <summary>Ya no forma parte de la biblioteca.</summary>
        DeBaja
    }
}
