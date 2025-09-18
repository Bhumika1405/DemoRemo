namespace OrderMVCProject.Models
{
    public class OrderResponseViewModel
    {
        public List<OrderViewModel> Orders { get; set; } = new();
        public decimal GrandTotal { get; set; }
        public string Message { get; set; } = "";
    }

    public class OrderViewModel
    {
        public int ID { get; set; }
        public string OrderNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedDate { get; set; }
        public List<OrderItemViewModel> Items { get; set; } = new();
    }

    public class OrderItemViewModel
    {
        public string ItemName { get; set; } = "";
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }
}
