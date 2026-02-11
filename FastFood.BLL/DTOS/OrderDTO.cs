

namespace FastFood.BLL.DTOS
{
    public class OrderDTO
    {
        public int Id { get; set; }                
        public string UserId { get; set; }        
        public string UserName { get; set; }      
        public DateTime OrderDate { get; set; }  
        public decimal TotalPrice { get; set; }    
        public string Status { get; set; }        
        public List<OrderItemDTO> Items { get; set; } = new(); 
    }
}
