using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// indica qué entidades se guardan y en qué tablas y columnas.
    /// </summary>
 
    public class ContextoBiblioteca : DbContext
    {
        /// <summary>
        /// Crea el contexto con las opciones que arma quien lo usa.
        /// </summary>
       
        public ContextoBiblioteca(DbContextOptions<ContextoBiblioteca> opciones) : base(opciones)
        {
        }

        /// <summary>Usuarios de los dos tipos, en una sola tabla.</summary>
        public DbSet<Usuario> Usuarios { get; set; }

        /// <summary>Libros </summary>
        public DbSet<Libro> Libros { get; set; }

        /// <summary>Ejemplares.</summary>
        public DbSet<Ejemplar> Ejemplares { get; set; }

        /// <summary>Préstamos, activos y devueltos.</summary>
        public DbSet<Prestamo> Prestamos { get; set; }

        /// <summary>Registro de avisos de vencimiento.</summary>
        public DbSet<Aviso> Avisos { get; set; }

        /// <summary>
        /// Crea un contexto conectado a PostgreSQL.
        /// </summary>
       
        internal static ContextoBiblioteca CrearParaPostgreSql(string cadenaConexion)
        {
            DbContextOptions<ContextoBiblioteca> opciones = new DbContextOptionsBuilder<ContextoBiblioteca>()
                .UseNpgsql(cadenaConexion)
                .Options;
            return new ContextoBiblioteca(opciones);
        }

        /// <summary>
        /// Indica la tabla y la columna de cada dato, y cómo se relacionan las tablas.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo que provee Entity Framework.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Usuario>(usuario =>
            {
                usuario.ToTable("usuario");
                usuario.Property(u => u.Id).HasColumnName("id");
                usuario.Property(u => u.Nombre).HasColumnName("nombre");
                usuario.Property(u => u.Apellido).HasColumnName("apellido");
                usuario.Property(u => u.Dni).HasColumnName("dni");
                usuario.Property(u => u.Email).HasColumnName("email");
                usuario.Property(u => u.Telefono).HasColumnName("telefono");
                usuario.Property(u => u.Activo).HasColumnName("activo");
                usuario.HasDiscriminator<string>("Tipo")
                    .HasValue<Administrador>("Administrador")
                    .HasValue<Simple>("Simple");
                usuario.Property<string>("Tipo").HasColumnName("tipo");
            });
            modelBuilder.Entity<Administrador>(administrador =>
            {
                administrador.Property(a => a.NombreUsuario).HasColumnName("nombre_usuario");
                administrador.Property(a => a.Contrasenia).HasColumnName("contrasenia");
            });
            modelBuilder.Entity<Simple>().Property(s => s.Puntaje).HasColumnName("puntaje");

            modelBuilder.Entity<Libro>(libro =>
            {
                libro.ToTable("libro");
                libro.Property(l => l.Id).HasColumnName("id");
                libro.Property(l => l.IdCatalogo).HasColumnName("id_catalogo");
                libro.Property(l => l.Isbn).HasColumnName("isbn");
                libro.Property(l => l.Titulo).HasColumnName("titulo");
                libro.Property(l => l.Autor).HasColumnName("autor");
                libro.Property(l => l.Anio).HasColumnName("anio");
                libro.Property(l => l.Editorial).HasColumnName("editorial");
                libro.Property(l => l.Catalogo).HasColumnName("catalogo");
                libro.HasMany(l => l.Ejemplares).WithOne(e => e.Libro).HasForeignKey("LibroId");
            });

            modelBuilder.Entity<Ejemplar>(ejemplar =>
            {
                ejemplar.ToTable("ejemplar");
                ejemplar.Property(e => e.Id).HasColumnName("id");
                // El estado se guarda como texto ("Disponible", "Prestado"...) para que la tabla se entienda sola.
                ejemplar.Property(e => e.Estado).HasColumnName("estado").HasConversion<string>();
                ejemplar.Property(e => e.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date");
                ejemplar.Property(e => e.FechaFin).HasColumnName("fecha_fin").HasColumnType("date");
                ejemplar.Property<int>("LibroId").HasColumnName("libro_id");
            });

            modelBuilder.Entity<Prestamo>(prestamo =>
            {
                prestamo.ToTable("prestamo");
                prestamo.Property(p => p.Id).HasColumnName("id");
                prestamo.Property(p => p.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date");
                prestamo.Property(p => p.FechaVencimiento).HasColumnName("fecha_vencimiento").HasColumnType("date");
                prestamo.Property(p => p.FechaDevolucion).HasColumnName("fecha_devolucion").HasColumnType("date");
                prestamo.HasOne(p => p.Usuario).WithMany().HasForeignKey("UsuarioId");
                prestamo.Property<int>("UsuarioId").HasColumnName("usuario_id");
                prestamo.HasOne(p => p.Ejemplar).WithMany().HasForeignKey("EjemplarId");
                prestamo.Property<int>("EjemplarId").HasColumnName("ejemplar_id");
            });

            modelBuilder.Entity<Aviso>(aviso =>
            {
                aviso.ToTable("aviso");
                aviso.Property(a => a.Id).HasColumnName("id");
                aviso.Property(a => a.FechaHora).HasColumnName("fecha_hora");
                aviso.Property(a => a.Resultado).HasColumnName("resultado").HasConversion<string>();
                aviso.HasOne(a => a.Prestamo).WithMany().HasForeignKey("PrestamoId");
                aviso.Property<int>("PrestamoId").HasColumnName("prestamo_id");
            });
        }
    }
}
