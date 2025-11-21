namespace CargoManagement.Application.MapperProfiles
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap(typeof(PaginateResponse<>), typeof(PaginateResponse<>));
        }
    }
}
