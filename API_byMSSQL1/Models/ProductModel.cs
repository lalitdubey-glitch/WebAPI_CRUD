namespace API_byMSSQL1.Models
{
    public class ProductModel
    {
        public string? name { get; set; }
        public decimal? price { get; set; }
        public int? stock { get; set; }
    }

    public class productUpdate
    {
        public int? id { get; set; }
        public string? name { get; set; }
        public decimal? price { get; set; }
        public int? stock { get; set; }
    }
    public class productResponse
    {
        public int? id { get; set; }
        public string? name { get; set; }
        public decimal? price { get; set; }
        public int? stock { get; set; }
    }
    public class APIResponse
    {
        public string? message  { get; set; }
        public bool success { get; set; }
        public int code { get; set; }
        public object? data { get; set; }
    }
}
