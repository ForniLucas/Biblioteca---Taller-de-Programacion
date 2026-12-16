using System;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// base de datos lista para usar, la crea si no existe, le aplica las migraciones
    /// pendientes y, si no hay ningún administrador, crea el inicial.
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
        /// Aplica las migraciones que falten (si la base no existe, primero la crea) y crea el
        /// administrador inicial si todavía no hay ninguno.
        /// Si ya está todo al día, no hace nada.
        /// </summary>
        
        public void Inicializar()
        {
            using (ContextoBiblioteca contexto = ContextoBiblioteca.CrearParaPostgreSql(cadenaConexion))
            {
                contexto.Database.Migrate();
                CrearAdministradorInicial(contexto);
            }
        }

        /// <summary>
        ///  crea admin la primera vez.
        /// </summary>
        private static void CrearAdministradorInicial(ContextoBiblioteca contexto)
        {
            if (contexto.Usuarios.OfType<Administrador>().Any())
            {
                return;
            }

            contexto.Usuarios.Add(new Administrador(
                "Administrador", "Inicial", "00000000", "admin@biblioteca.local", null,
                "admin", "admin"));
            contexto.SaveChanges();
        }
    }
}
