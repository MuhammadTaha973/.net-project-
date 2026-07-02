using Microsoft.EntityFrameworkCore;

using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Gaming_store.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category title is required")]
        [StringLength(100)]
        [DisallowNull]
        public string Title { get; set; }
    }
}
