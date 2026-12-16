using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PowerGym.Nucleo.Modelos;
using PowerGym.Modelos;
using System.Threading.Tasks;

namespace PowerGym.Nucleo.Datos
{
    /// <summary>
    /// Puente entre las clases del dominio y las tablas de la base de datos.
    /// </summary>
    public class PowerGymContexto : DbContext
    {
        public PowerGymContexto(DbContextOptions<PowerGymContexto> opciones) : base(opciones) { }

        
        public DbSet<Persona> Personas => Set<Persona>();
        public DbSet<Rutina> Rutinas => Set<Rutina>();
        public DbSet<Visitas> RegistroVisitas => Set<Visitas>();
        public DbSet<Medicion> Mediciones => Set<Medicion>();
        public DbSet<ClasesGimnasio> Clases => Set<ClasesGimnasio>();
        public DbSet<Insignia> Insignias => Set<Insignia>();
        public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<Factura> Facturas => Set<Factura>();
        public DbSet<Configuracion> Configuraciones => Set<Configuracion>();
        protected override void OnModelCreating(ModelBuilder modelo)
        {
            ConfigurarPersonas(modelo);
            ConfigurarRutinas(modelo);
            ConfigurarRegistros(modelo);
            ConfigurarClases(modelo);
            ConfigurarInsignias(modelo);
            ConfigurarPagos(modelo);
        }

        private static void ConfigurarPersonas(ModelBuilder modelo)
        {
            modelo.Entity<Persona>(p =>
            {
                p.ToTable("Personas");
                p.HasIndex(x => x.NombreUsuario).IsUnique();  
               
                p.HasDiscriminator<string>("Rol")
                 .HasValue<Usuario>("Usuario")
                 .HasValue<Entrenador>("Entrenador")
                 .HasValue<Administrador>("Administrador");
            });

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
                 .IsRequired(false);   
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


            modelo.Entity<InsigniaLogro>().Property(x => x.Tipo)
                  .HasColumnName("TipoLogro").HasConversion<string>();
            modelo.Entity<InsigniaVerguenza>().Property(x => x.Tipo)
                  .HasColumnName("TipoVerguenza").HasConversion<string>();
        }

        private static void ConfigurarPagos(ModelBuilder modelo)
        {
            modelo.Entity<Pago>(p =>
            {
                p.ToTable("Pagos");
                p.Property(x => x.Estado).HasConversion<string>();
                p.HasIndex(x => new { x.IdUsuario, x.Periodo }).IsUnique();   // una mensualidad por usuario y mes
                p.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario);
            });

            modelo.Entity<Factura>(f =>
            {
                f.ToTable("Facturas");
                f.HasIndex(x => x.Numero).IsUnique();
                f.HasIndex(x => x.IdPago).IsUnique();
                f.HasOne<Pago>().WithMany().HasForeignKey(x => x.IdPago);
            });

            modelo.Entity<Configuracion>(c =>
            {
                c.ToTable("Configuracion");
                c.HasIndex(x => x.Clave).IsUnique();
            });
        }
    }
}
