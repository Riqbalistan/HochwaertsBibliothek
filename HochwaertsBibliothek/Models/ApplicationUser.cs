namespace HochwaertsBibliothek.Models
{
    using Microsoft.AspNetCore.Identity;

    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public bool IstSchueler { get; set; }
        public ICollection<Ausleihe> Ausleihen { get; set; } = new List<Ausleihe>();
    }

}
