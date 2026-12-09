namespace debra_project.Models
{
    public class Order
    {
        public int order_id { get; set; }
        public User user { get; set; }
        public DateTime order_date { get; set; }
        public string address { get; set; }
        public string status { get; set; }
        public string payment_method { get; set; }
        public string shipping_method { get; set; }
    }
}
