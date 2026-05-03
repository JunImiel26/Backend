using AutoMapper;
using Cinema.Aplicattion.DTos.Categoria;
using Cinema.Aplicattion.DTos.Pelicula;
using Cinema.Domain.Entities;


namespace Cinema.Aplicattion.Mappings
{
    public class MappingProfile : Profile 
    {

        public MappingProfile()

            {
                #region Mapeo de Categorias
                CreateMap<Categoria,CategoriaDto>();
                CreateMap<CategoriaCrearDto, Categoria>();
                CreateMap<CategoriaActualizarDto, Categoria>().ForMember(c => c.Id, opt => opt.Ignore());


            #endregion


            #region Mapeo de Peliculas

            CreateMap<Pelicula, PeliculaDto>();
 
            CreateMap<PeliculaCrearDto, Pelicula>();

            CreateMap<PeliculaActualizarDto, Pelicula>()
                .ForMember(p => p.Id, opt => opt.Ignore())
                .ForMember(p => p.FechaRegistro, opt => opt.Ignore());

            #endregion
        }




    }
}
