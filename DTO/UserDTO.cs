using Wardrobe.Models;

namespace Wardrobe.DTO
{
    public class UserDTO
    {
        public string Username { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public string FullName { get; set; }

        public string ProfilePictureUrl { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid UserId { get; set; }

        public virtual ICollection<Outfit> Outfits { get; set; } = new List<Outfit>();
    }
}
