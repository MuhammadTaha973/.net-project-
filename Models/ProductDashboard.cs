using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;
namespace Gaming_store.Models
{
    public class ProductDashboard
    {
        public int ProductId {  get; set; }
        public string Title { get; set; }
        public bool Rating { get; set; }
        public decimal Price { get; set; }
        public string Genre { get; set; }
        public int Genreid { get; set; }
        public int Stock { get; set; }
        public int Quantity { get; set; }
        public bool avilability => Stock > 0;
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
        
    }
}
