namespace OrderMVCProject.Models
{
    public class OrderHistoryViewModel
    {
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; } 
        public decimal Total { get; set; }
        public string Items { get; set; } 
        public DateTime CreatedDate { get; set; }
    }
}
