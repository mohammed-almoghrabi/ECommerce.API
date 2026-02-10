namespace ECommerce.API.Data
{
    public class Product
    {
        public int CategoryId {  get; set; }

        public Categories Categories { get; set; }
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Price { get; set; }
        public string? Description { get; set; }
    }
}
