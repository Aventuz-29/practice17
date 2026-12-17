using System.ComponentModel;

namespace WebApplication1.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Название бренда
        public string Country { get; set; } = string.Empty; // Страна

        // У одного производителя много комплектующих
        public List<Component> Components { get; set; } = new();
    }
}