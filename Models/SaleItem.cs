using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaming_store.Models
{
    public class SaleItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sale_id")]
        public int SaleId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("unit_price", TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        // Navigation property back to Sale
        [ForeignKey("SaleId")]
        public virtual Sale Sale { get; set; } = null!;

        // ADD THIS: Link to Product for reporting game titles
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }
}