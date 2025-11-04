using Microsoft.EntityFrameworkCore;
using myapi.Models.Domain.Entities;

namespace myapi.Models.Data
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
        }

        // ⬇️ Lo que ya tenías
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Category> Categories { get; set; }

        // ⬇️ Nuevos DbSet (no eliminan nada)
        public DbSet<User> Users => Set<User>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        public DbSet<Product> Products { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed de Category (lo tuyo)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Software" },
                new Category { Id = 2, Name = "Hardware" },
                new Category { Id = 3, Name = "Network" }
            );

            // ============================
            //  Mapeos NUEVOS (requeridos)
            // ============================

            // USER
            modelBuilder.Entity<User>(b =>
            {
                b.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
                b.Property(x => x.LastName).HasMaxLength(100).IsRequired();
                b.Property(x => x.Email).HasMaxLength(256).IsRequired();
                b.HasIndex(x => x.Email).IsUnique();
                b.Property(x => x.City).HasMaxLength(120);
            });

            // AUTHOR
            modelBuilder.Entity<Author>(b =>
            {
                b.Property(x => x.Name).HasMaxLength(150).IsRequired();
                b.Property(x => x.Country).HasMaxLength(120).IsRequired();
            });

            // BOOK
            modelBuilder.Entity<Book>(b =>
            {
                b.Property(x => x.Title).HasMaxLength(200).IsRequired();
                b.Property(x => x.ISBN).HasMaxLength(20).IsRequired();
                b.HasIndex(x => x.ISBN).IsUnique();
                b.Property(x => x.Price).HasPrecision(18, 2);

                b.HasOne(x => x.Author)
                    .WithMany(a => a.Books)
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ORDER
            modelBuilder.Entity<Order>(b =>
            {
                b.Property(x => x.Total).HasPrecision(18, 2);

                b.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ORDER ITEM
            modelBuilder.Entity<OrderItem>(b =>
            {
                b.Property(x => x.UnitPrice).HasPrecision(18, 2);

                b.HasOne(i => i.Order)
                    .WithMany(o => o.Items)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(i => i.Book)
                    .WithMany(bk => bk.OrderItems)
                    .HasForeignKey(i => i.BookId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
