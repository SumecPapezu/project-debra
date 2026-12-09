namespace debra_project.Models
{
    public class Order
    {
        public int order_id { get; set; }
        public Product product_id { get; set; }
        public int product_count { get; set; }
        public Category category { get; set; }
    }
}
