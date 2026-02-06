using AutoMapper;
using AutoMapperSample.DTO;
using AutoMapperSample.Models;

namespace AutoMapperSample.Mappings
{
    public class JobProfile : Profile
    {
        public JobProfile()
        {
            CreateMap<Job,JobDTO>()
                .ReverseMap();

        }
    }
}
