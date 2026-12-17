using System.ComponentModel;

namespace WebApplication1.Models
{
    public class Category
    {
        public int Id { get; set; } // Первичный ключ (уникальный номер)
        public string Name { get; set; } = string.Empty; // Название категории

        // Навигационное свойство: у одной категории может быть много комплектующих
        public List<Component> Components { get; set; } = new();
    }
}