using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaming_store.Models
{
    public class Purchase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "User ID")] // Capital 'N' fixes Error 1
        public int UserId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Total must be greater than zero.")]
        public decimal Total { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Ordered At")]
        public DateTime OrderedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        // If this still shows a red underline, it means we need to create the PurchaseItem.cs file next!
        public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
    }
}