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
        CreateMap<Mandal, MandalResponse>();
        CreateMap<MandalImage, MandalImageResponse>()
            .ForMember(dest => dest.ImageId, opt => opt.MapFrom(src => src.MandalImageId));
        CreateMap<MandalEvent, MandalEventResponse>()
            .ForMember(dest => dest.EventId, opt => opt.MapFrom(src => src.MandalEventId));

        // Advertisement mappings
        CreateMap<Advertisement, AdvertisementResponse>();
        CreateMap<AdvertisementImage, AdvertisementImageResponse>()
            .ForMember(dest => dest.ImageId, opt => opt.MapFrom(src => src.AdvertisementImageId));
    }
} 