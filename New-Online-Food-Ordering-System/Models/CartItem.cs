namespace New_Online_Food_Ordering_System.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public required string Image { get; set; }
        public int Quantity { get; set; }
    }
}