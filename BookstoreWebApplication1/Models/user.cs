using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookstoreWebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [JsonIgnore] // never return the password hash (column is still NOT NULL since it's a non-nullable string)
        public string Password { get; set; } = null!;

        public string Role { get; set; } = "Customer";
        // public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
