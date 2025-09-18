using Wardrobe.Models;

namespace Wardrobe.IDAO
{
    public interface OutfitIDAO
    {
        public List<Outfit> getAllOutfitsByUserId(Guid userId);

        public  Task AddOutfit(Outfit outfit);

        public  Task RemoveOutfit(Guid outfitId);

    }
}
