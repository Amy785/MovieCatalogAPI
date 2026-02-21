using MovieCatalogAPI.Models;
using System.ComponentModel.DataAnnotations;

public class Movie
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    public int Year { get; set; }

    [Required]                
    public int GenreId { get; set; }
    
    public Genre Genre { get; set; } // optional

    public List<Review> Reviews { get; set; } = new List<Review>();
}