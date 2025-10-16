using System.ComponentModel.DataAnnotations.Schema;

namespace shoppingwebapi.Data
{
    [Table("product")]
    public class product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string brand { get; set; } = string.Empty;
        public int size { get; set; }
        public int price { get; set; }
    }
}
