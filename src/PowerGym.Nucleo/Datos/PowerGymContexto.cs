using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PowerGym.Modelos;

namespace PowerGym.Nucleo.Datos
{
    /// <summary>
    /// Puente entre las clases del dominio y las tablas de la base de datos.
    /// </summary>
   
    
        public class PowerGymContexto : DbContext
        {
            public PowerGymContexto(DbContextOptions<PowerGymContexto> opciones) : base(opciones) { }

            // Cada DbSet es una tabla. Usuarios y entrenadores comparten la tabla Personas.
            public DbSet<Persona> Personas => Set<Persona>();
            public DbSet<Rutina> Rutinas => Set<Rutina>();
            public DbSet<Visitas> RegistroVisitas => Set<Visitas>();
            public DbSet<Medicion> Mediciones => Set<Medicion>();
            public DbSet<ClasesGimnasio> Clases => Set<ClasesGimnasio>();
            public DbSet<Insignia> Insignias => Set<Insignia>();
            public DbSet<Notificacion> Notificaciones => Set<Notificacion>();

            protected override void OnModelCreating(ModelBuilder modelo)
            {
                ConfigurarPersonas(modelo);
                ConfigurarRutinas(modelo);
                ConfigurarRegistros(modelo);
                ConfigurarClases(modelo);
                ConfigurarInsignias(modelo);
            }

            private static void ConfigurarPersonas(ModelBuilder modelo)
            {
                modelo.Entity<Persona>(p =>
                {
                    p.ToTable("Personas");
                    p.HasIndex(x => x.NombreUsuario).IsUnique();   // el login no admite repetidos
                                                                   // Herencia en una sola tabla: la columna Rol dice qué clase es cada fila.
                    p.HasDiscriminator<string>("Rol")
                     .HasValue<Usuario>("Usuario")
                     .HasValue<Entrenador>("Entrenador")
                     .HasValue<Administrador>("Administrador");

                    p.Property(x => x.Activo).HasDefaultValue(true);
                    
                });

                // El enum se guarda como texto legible ("Personal"), no como número.
                modelo.Entity<Entrenador>().Property(e => e.Tipo).HasConversion<string>();

                modelo.Entity<Usuario>().HasOne<Entrenador>().WithMany()
                      .HasForeignKey(u => u.IdEntrenador).OnDelete(DeleteBehavior.Restrict);
            }

            private static void ConfigurarRutinas(ModelBuilder modelo)
            {
                modelo.Entity<Rutina>(r =>
                {
                    r.ToTable("Rutinas");
                    r.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                    r.HasOne<Entrenador>().WithMany().HasForeignKey(x => x.IdEntrenador)
                     .OnDelete(DeleteBehavior.Restrict);

                    // Ejercicio no tiene Id propio: pertenece a su rutina (tipo "owned").
                    r.OwnsMany(x => x.Ejercicios, e =>
                    {
                        e.ToTable("Ejercicios");
                        e.WithOwner().HasForeignKey("IdRutina");
                        e.Property<int>("Id");
                        e.HasKey("Id");
                    });
                });
            }

            private static void ConfigurarRegistros(ModelBuilder modelo)
            {
                modelo.Entity<Visitas>(v =>
                {
                    v.ToTable("Visitas");
                    v.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                    v.HasOne<ClasesGimnasio>().WithMany().HasForeignKey(x => x.IdClase)
                     .IsRequired(false);   // IdClase vacío = entrenamiento libre
                });

                modelo.Entity<Medicion>(m =>
                {
                    m.ToTable("Mediciones");
                    m.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                });

                modelo.Entity<Notificacion>(n =>
                {
                    n.ToTable("Notificaciones");
                    n.Property(x => x.Tipo).HasConversion<string>();
                    n.HasOne<Persona>().WithMany().HasForeignKey(x => x.IdDestinatario);
                });
            }

            private static void ConfigurarClases(ModelBuilder modelo)
            {
                modelo.Entity<ClasesGimnasio>(c =>
                {
                    c.ToTable("Clases");
                    c.HasDiscriminator<string>("Tipo")
                     .HasValue<Yoga>("Yoga")
                     .HasValue<Crossfit>("Crossfit")
                     .HasValue<Zumba>("Zumba")
                     .HasValue<Pilates>("Pilates")
                     .HasValue<GimnasioLibre>("GimnasioLibre");
                    c.HasOne<Entrenador>().WithMany().HasForeignKey(x => x.IdEntrenador)
                     .OnDelete(DeleteBehavior.Restrict);
                });
            }

            private static void ConfigurarInsignias(ModelBuilder modelo)
            {
                modelo.Entity<Insignia>(i =>
                {
                    i.ToTable("Insignias");
                    i.HasDiscriminator<string>("Categoria")
                     .HasValue<InsigniaLogro>("Logro")
                     .HasValue<InsigniaVerguenza>("Verguenza");
                    i.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
                });

                // Las dos hijas tienen una propiedad "Tipo": cada una usa su propia columna.
                modelo.Entity<InsigniaLogro>().Property(x => x.Tipo)
                      .HasColumnName("TipoLogro").HasConversion<string>();
                modelo.Entity<InsigniaVerguenza>().Property(x => x.Tipo)
                      .HasColumnName("TipoVerguenza").HasConversion<string>();
            }
        }
}
