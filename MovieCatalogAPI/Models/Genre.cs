using System.ComponentModel.DataAnnotations;

namespace MovieCatalogAPI.Models
{
    public class Genre
    {
        [Required]
        public int Id { get; set; }  // Primary key
       
        public string Name { get; set; }      // Genre name
        public List<Movie> Movies { get; set; } = new List<Movie>(); // no [Required] // Movies in this genre
    }
}
