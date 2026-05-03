using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Cinema.Infrastucture.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Pelicula> Peliculas => Set<Pelicula>();

        protected override void OnModelCreating(ModelBuilder Builder)
        {
            base.OnModelCreating(Builder);

            //categorias
            Builder.Entity<Categoria>(static entity => { 
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedOnAdd();

                entity.Property(c => c.NombreCategoria)
                    .IsRequired()
                    .HasMaxLength(40);

                entity.Property(c => c.FechaRegistro)
                    .IsRequired ()
                    .HasColumnType("date");

                //restricion de nombre unico
                entity.HasIndex(c => c.NombreCategoria)
                    .IsUnique();
            }
            );
            //Peliculas
            Builder.Entity<Pelicula>(static entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).ValueGeneratedOnAdd();

                entity.Property(p => p.Titulo)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(p => p.Descripcion)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(p => p.FechaLanzamiento)
                    .IsRequired()
                    .HasColumnType("date");

                entity.Property(p => p.DuracionMinutos)
                    .IsRequired()
                    ;
                entity.Property(p => p.ImagenUrl)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(p => p.FechaRegistro)
                    .IsRequired()
                    .HasColumnType("date");

                //relacion con categoria
                entity.HasOne(p => p.Categoria)
                    .WithMany(c => c.Peliculas)
                    .HasForeignKey(p => p.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

            });

        }

    }
}
