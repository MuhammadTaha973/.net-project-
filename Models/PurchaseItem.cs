using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaming_store.Models
{
    public class PurchaseItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PurchaseId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.00, double.MaxValue, ErrorMessage = "Unit cost cannot be negative.")]
        [Display(Name = "Unit Cost")]
        public decimal UnitCost { get; set; }

        
        [ForeignKey("PurchaseId")]
        public virtual Purchase? Purchase { get; set; }

        // Foreign key relation pointing to the product being restocked
        // (Note: Since we haven't modified your Product model yet, we make this virtual)
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}