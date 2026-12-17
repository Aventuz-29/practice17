namespace WebApplication1.Models
{
    public class Component
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Модель (например, RTX 4060)
        public decimal Price { get; set; } // Цена (для денег всегда decimal)
        public int StockQuantity { get; set; } // Количество на складе

        // Связь с Категорией (Внешний ключ + ссылка на объект)
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Связь с Производителем
        public int ManufacturerId { get; set; }
        public Manufacturer? Manufacturer { get; set; }

        // Одна комплектующая может встречаться во многих заказах
        public List<Order> Orders { get; set; } = new();
    }
}