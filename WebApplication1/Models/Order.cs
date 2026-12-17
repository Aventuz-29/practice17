namespace WebApplication1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty; // Имя клиента
        public DateTime OrderDate { get; set; } // Дата заказа
        public int Quantity { get; set; } // Сколько штук заказали

        // Связь с Комплектующей
        public int ComponentId { get; set; }
        public Component? Component { get; set; }
    }
}