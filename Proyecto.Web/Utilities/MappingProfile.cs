using AutoMapper;
using Proyecto.Web.Data.Dtos;
using Proyecto.Web.Data.Entities;

namespace Proyecto.Web.Utilities
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Usuario, UsuarioDto>().ReverseMap().ReverseMap();
        }
    }
}
