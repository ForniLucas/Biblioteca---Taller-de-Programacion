using System;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// base de datos lista para usar, la crea si no existe y le aplica las migraciones
    /// pendientes
    /// </summary>
    public class InicializadorBaseDatos
    {
        private readonly string cadenaConexion;

        /// <summary>
        /// Crea el inicializador para una base de PostgreSQL.
        /// </summary>
    
        public InicializadorBaseDatos(string cadenaConexion)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                throw new ArgumentException("La cadena de conexión está vacía.", nameof(cadenaConexion));
            }
            this.cadenaConexion = cadenaConexion;
        }

        /// <summary>
        /// Aplica las migraciones que falten (si la base no existe, primero la crea).
        /// Si ya está todo al día, no hace nada.
        /// </summary>
        
        public void Inicializar()
        {
            using (ContextoBiblioteca contexto = ContextoBiblioteca.CrearParaPostgreSql(cadenaConexion))
            {
                contexto.Database.Migrate();
            }
        }
    }
}
