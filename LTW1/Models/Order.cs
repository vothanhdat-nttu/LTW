using System.ComponentModel.DataAnnotations.Schema;

namespace LTW1.Models
{
    [Table("Order")]
    public class Order
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public string CustomerName { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string? Note { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }
    }
}
