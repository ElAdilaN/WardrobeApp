using AutoMapper;
using Wardrobe.DTO;
using Wardrobe.Models;

namespace Wardrobe.MappingProfiles
{
    public class OutfitProfile : Profile 
    {
        public OutfitProfile() {
            CreateMap<Outfit, OutfitDTO>();
            CreateMap<List<Outfit>, List< OutfitDTO>>();
        }
    }
}
