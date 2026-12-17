using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        // Конструктор принимает настройки подключения (из Program.cs)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Таблицы в базе данных
        public DbSet<Category> Categories { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<Order> Orders { get; set; }

        // Настройка моделей, связей и тестовых данных через Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Настройка точности для цены (18 цифр всего, 2 после запятой)
            modelBuilder.Entity<Component>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);

            // 2. Явная настройка связей (Один ко многим)
            modelBuilder.Entity<Component>()
                .HasOne(c => c.Category)
                .WithMany(cat => cat.Components)
                .HasForeignKey(c => c.CategoryId);

            modelBuilder.Entity<Component>()
                .HasOne(c => c.Manufacturer)
                .WithMany(m => m.Components)
                .HasForeignKey(c => c.ManufacturerId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Component)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.ComponentId);

            // 3. Заполнение тестовыми данными (по 5 записей на сущность)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Процессоры" },
                new Category { Id = 2, Name = "Видеокарты" },
                new Category { Id = 3, Name = "Оперативная память" },
                new Category { Id = 4, Name = "Материнские платы" },
                new Category { Id = 5, Name = "SSD накопители" }
            );

            modelBuilder.Entity<Manufacturer>().HasData(
                new Manufacturer { Id = 1, Name = "AMD", Country = "США" },
                new Manufacturer { Id = 2, Name = "Intel", Country = "США" },
                new Manufacturer { Id = 3, Name = "NVIDIA", Country = "США" },
                new Manufacturer { Id = 4, Name = "Kingston", Country = "США" },
                new Manufacturer { Id = 5, Name = "ASUS", Country = "Тайвань" }
            );

            modelBuilder.Entity<Component>().HasData(
                new Component { Id = 1, Name = "Ryzen 5 5600X", Price = 14500.00m, StockQuantity = 12, CategoryId = 1, ManufacturerId = 1 },
                new Component { Id = 2, Name = "Core i5-12400F", Price = 13200.00m, StockQuantity = 8, CategoryId = 1, ManufacturerId = 2 },
                new Component { Id = 3, Name = "GeForce RTX 4060", Price = 34900.00m, StockQuantity = 5, CategoryId = 2, ManufacturerId = 3 },
                new Component { Id = 4, Name = "FURY Beast 16GB DDR4", Price = 4500.00m, StockQuantity = 25, CategoryId = 3, ManufacturerId = 4 },
                new Component { Id = 5, Name = "TUF Gaming B550M", Price = 12800.00m, StockQuantity = 7, CategoryId = 4, ManufacturerId = 5 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, CustomerName = "Иван Петров", OrderDate = new DateTime(2026, 12, 1), Quantity = 1, ComponentId = 1 },
                new Order { Id = 2, CustomerName = "Анна Смирнова", OrderDate = new DateTime(2026, 12, 2), Quantity = 2, ComponentId = 4 },
                new Order { Id = 3, CustomerName = "Дмитрий Соколов", OrderDate = new DateTime(2026, 12, 3), Quantity = 1, ComponentId = 3 },
                new Order { Id = 4, CustomerName = "Елена Волкова", OrderDate = new DateTime(2026, 12, 4), Quantity = 1, ComponentId = 5 },
                new Order { Id = 5, CustomerName = "Максим Морозов", OrderDate = new DateTime(2026, 12, 5), Quantity = 3, ComponentId = 2 }
            );
        }
    }
}