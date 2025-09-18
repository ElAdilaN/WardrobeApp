using Wardrobe.IDAO;
using Wardrobe.Models;

namespace Wardrobe.DAO
{
    public class OutfitDAO : OutfitIDAO
    {

        private readonly WardrobeContext _context;
        
        
        public OutfitDAO(WardrobeContext wardrobe)
        {
            _context = wardrobe;
        }        
        

        public List<Outfit> getAllOutfitsByUserId(Guid userId)
        {
            try
            {
                var result = _context.Outfits.Where( o => o.UserId == userId).ToList();

                if (result == null)
                {
                    throw new Exception("Not found");
                }
                return result;


            }catch(Exception ex)
            {
                throw new Exception("Error :",ex);
            }
        }

        public async Task AddOutfit(Outfit outfit)
        {
            try
            {
               _context.Outfits.Add(outfit);
                await _context.SaveChangesAsync();
            }catch(Exception ex)
            {
                throw new Exception("Failed to add outfit ", ex);
            }
        }


        public async Task RemoveOutfit(Guid outfitId)
        {
            try
            {

                var outfit = _context.Outfits.Where( o => o.OutfitId == outfitId).FirstOrDefault();

                if (outfit == null) 
                    throw new Exception($"Outfit with id {outfitId} not found ");

                _context.Remove(outfit);
                await _context.SaveChangesAsync();
            }catch(Exception ex)
            {
                throw new Exception($"Failed to remove outfitId: {outfitId}", ex);
            }
        }

    }
}
