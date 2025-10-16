using shoppingwebapi.Data;

namespace shoppingwebapi.models
{
    public class ordermodel
    {
        public int Id { get; set; }
        public string name { get; set; } = string.Empty;
        public string adderss { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
    }
}
