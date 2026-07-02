using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Gaming_store.Models
{
    public class PurchaseViewModel
    {
        [Required(ErrorMessage = "Please select a system user.")]
        [Display(Name = "Purchasing User")]
        public int UserId { get; set; }

        [Required]
        [Display(Name = "Order Timestamp")]
        public DateTime OrderedAt { get; set; } = DateTime.Now;

        // This list captures all the rows added dynamically on the frontend form
        public List<PurchaseItemInput> Items { get; set; } = new List<PurchaseItemInput>();
    }

    public class PurchaseItemInput
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required]
        [Range(0.00, double.MaxValue, ErrorMessage = "Cost cannot be negative.")]
        public decimal UnitCost { get; set; }
    }
}