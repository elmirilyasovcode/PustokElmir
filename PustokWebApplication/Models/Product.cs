using MVCTask__.Models.BaseEntity;

namespace MVCTask__.Models
{
    public class Product:Base
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }
        public string ImageUrl { get; set; }
    }
}
