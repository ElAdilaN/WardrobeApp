using AutoMapper;
using Wardrobe.DTO;
using Wardrobe.IDAO;
using Wardrobe.Models;

namespace Wardrobe.Services
{
    public class OutfitService
    {

        private readonly OutfitIDAO _outfitIDAO;
        private readonly IMapper _mapper;
        public OutfitService(OutfitIDAO outfitIDAO, IMapper mapper )
        {
            _outfitIDAO = outfitIDAO;
            _mapper = mapper;
        }

        public List<OutfitDTO>  getAllOutfitsByUserId(Guid userId)
        {
            try
            {
                var outfits = _outfitIDAO.getAllOutfitsByUserId(userId);
                return _mapper.Map<List<OutfitDTO>>(outfits);

            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retreive all outfits for User id {userId}", ex);
            }
            
        }


        public void AddOutfit(OutfitDTO outfitDTO)
        {
            try
            {
                Outfit outfit = _mapper.Map<Outfit>(outfitDTO);

                _outfitIDAO.AddOutfit(outfit);

            }
            catch (Exception ex)
            {
                throw new Exception("Failed to add outfit ", ex);
            }
        }


        public void RemoveOutfit(OutfitDTO outfitDTO)
        {
        }








    }
}
