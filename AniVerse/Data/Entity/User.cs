using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniVerse.Data.Entity
{
    public class User
    {
        public int UserId { get; set; }
        [Required(ErrorMessage = "Kullanıcı Adı Boş bırakılamaz")]
        public string UserName { get; set; }
        [Column(TypeName = "varchar(11)") ,Required(ErrorMessage = "Şifre Boş bırakılamaz")]
        public string UserPassword { get; set; }
        [Column(TypeName = "varchar(1)"), Required(ErrorMessage = "Rol Boş bırakılamaz")]
        public string UserRole { get; set; }
        public bool Status { get; set; }
        public IList<Movie> Movies { get; set; } = new List<Movie>();
    }
}
