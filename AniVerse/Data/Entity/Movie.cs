using System.ComponentModel.DataAnnotations;

namespace AniVerse.Data.Entity
{
    public class Movie
    {
        public int MovieId { get; set; }
        [Required(ErrorMessage = "Anime Adı Boş bırakılamaz")]
        public string MovieName { get; set; }
        public string? MovieDescription { get; set; }
        public DateOnly? MovieDate { get; set; }
        public string? MovieProducer { get; set; }
        public string? MovieImageUrl { get; set; }
        [Required(ErrorMessage = "Anime Bölüm Boş bırakılamaz")]
        public int MovieParts { get; set; }
        [Required(ErrorMessage = "Anime Puanı Boş bırakılamaz")]
        public decimal MoviePoints { get; set; }
        public bool Status { get; set; }
        public IList<Category> Categories { get; set; } = new List<Category>();
        public IList<User> Users { get; set; } = new List<User>();
    }
}
