using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gaming_store.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }
        public string title { get; set; }

        public bool rating { get; set; }
        public decimal price { get; set; }
        
        public bool avilability => stock > 0;
        public int stock { get; set; }
        public int GenreId { get; set; }
        [ForeignKey("GenreId")]
        public Genre Genre { get; set; }
    }
}
