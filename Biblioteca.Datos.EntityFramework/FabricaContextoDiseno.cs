using Microsoft.EntityFrameworkCore.Design;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Le permite a las herramientas de Entity Framework crear el contexto para generar migraciones. La aplicación no la usa.
    /// </summary>
    public class FabricaContextoDiseno : IDesignTimeDbContextFactory<ContextoBiblioteca>
    {
        /// <summary>
        /// Crea un contexto configurado para PostgreSQL. 
        /// </summary>

        public ContextoBiblioteca CreateDbContext(string[] args)
        {
            return ContextoBiblioteca.CrearParaPostgreSql("Host=localhost;Database=biblioteca;Username=postgres");
        }
    }
}
