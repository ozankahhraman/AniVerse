using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace AniVerse.Data.Entity
{
    public class Category
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Katogori Adı Boş bırakılamaz")]
        public string CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public bool Status { get; set; }
        public IList<Movie> Movies { get; set; } = new List<Movie>();
    }
}
