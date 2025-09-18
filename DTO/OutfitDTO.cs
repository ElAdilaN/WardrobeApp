using Wardrobe.Models;

namespace Wardrobe.DTO
{
    public class OutfitDTO
    {
        public string ImageUrl { get; set; }

        public byte[] ImageData { get; set; }

        public string Type { get; set; }

        public string Color { get; set; }

        public string Style { get; set; }

        public string RawCaption { get; set; }

        public DateTime? CreatedAt { get; set; }

        public Guid OutfitId { get; set; }

        public Guid UserId { get; set; }

        public virtual User User { get; set; }
    }
}
