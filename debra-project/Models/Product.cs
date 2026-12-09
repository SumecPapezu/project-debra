namespace debra_project.Models
{
    public class Product
    {
        public int product_id { get; set; }
        public int description { get; set; }
        public int in_stock { get; set; }
        public int unit_price { get; set; }
        public int category_id { get; set; }
        public float dph { get; set; }

    }
}
