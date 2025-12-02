using AutoMapper;
using GaneshFestivalAPI.DTOs.Advertisements;
using GaneshFestivalAPI.DTOs.Mandals;
using GaneshFestivalAPI.Entities;

namespace GaneshFestivalAPI.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Mandal mappings
        CreateMap<Mandal, MandalResponse>()
            .ForMember(dest => dest.CreatedByAdminName, opt => opt.MapFrom(src => src.CreatedByUser.FullName));
        
        CreateMap<MandalImage, MandalImageResponse>();
        CreateMap<MandalEvent, MandalEventResponse>();
        
        // Advertisement mappings
        CreateMap<Advertisement, AdvertisementResponse>()
            .ForMember(dest => dest.AdvertiserName, opt => opt.MapFrom(src => src.Advertiser.Name));
        
        CreateMap<AdvertisementImage, AdvertisementImageResponse>();
    }
} 