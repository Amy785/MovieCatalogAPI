using System.ComponentModel.DataAnnotations;

namespace MovieCatalogAPI.Models
{
    public class Review
    {
        public int Id { get; set; }  // Primary key

        [Required]
        public int Rating { get; set; }        // 1-5 stars
        public string Comment { get; set; }

        [Required] // Must link to a Movie
        public int MovieId { get; set; }       // Foreign key
        public Movie Movie { get; set; }       // Navigation property
        
        public int UserId { get; set; }        // Foreign key
        public User User { get; set; }         // Navigation property
    }
}