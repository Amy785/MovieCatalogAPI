using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;

namespace MovieCatalogAPI.Models
{
    public class User
    {
        public int Id { get; set; }   // Primary key

        [Required] // Must provide an email
        public string Email { get; set; }
        [Required] // Must provide a password
        public string PasswordHash { get; set; }
        public string Role { get; set; }       // e.g., Admin, User

        public List<Review> Reviews { get; set; } = new List<Review>();// Reviews written by this user
    }
}