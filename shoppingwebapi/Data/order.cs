using System.ComponentModel.DataAnnotations.Schema;

namespace shoppingwebapi.Data
{
    [Table("order")]
    public class order
    {
        public int Id { get; set; }
        public int productid { get; set; }
        public virtual product product { get; set; }
        public string name { get; set; } = string.Empty;
        public string adderss { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
    }
}
