using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace OrderService.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string ProductName { get; set; } = string.Empty;
        [Required]
        public required int Quantity { get; set; } = 0;
        [Required]
        [Precision(18, 2)]
        public required decimal Price { get; set; } = decimal.Zero;
    }
}