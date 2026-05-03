

using AutoMapper;
using Cinema.Aplicattion.DTos.Categoria;
using Cinema.Aplicattion.Interface.Repository;
using Cinema.Aplicattion.Interface.Service;
using Cinema.Domain.Entities;


namespace Cinema.Aplicattion.Mappings
{
    public class Categoriaservice : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;
        private readonly IMapper _mapper;

        public Categoriaservice(ICategoriaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CategoriaDto> ActualizarAsync(int id,CategoriaActualizarDto dto)
        {
            var registro = await _repository.ObterPorIdAsync(id);
            if (registro == null) throw new Exception("Registro no encontrado");

            var nuevoNombre = dto.NombreCategoria.Trim();

            //VALIDAR DUPLICADOS SOLO SI EL NOMBRE CAMBIO

            if (!string.Equals(registro.NombreCategoria.Trim(), nuevoNombre, StringComparison.OrdinalIgnoreCase)){
                var siExiste = await _repository.ExisteNombreAsync(nuevoNombre);
                                if (siExiste) throw new InvalidOperationException ($"Ya existe un registro con el nombre:'{dto.NombreCategoria}'");
            }

            _mapper.Map(dto, registro);
            await _repository.ActualizarAsync(registro);
            return _mapper.Map<CategoriaDto>(registro);

        }

        public async Task<IEnumerable<CategoriaDto>> BuscarCategoriaAsync(string nombre)
        {
            var registros = await _repository.BuscarCategoriaAsync(nombre);
            return _mapper.Map<IEnumerable<CategoriaDto>>(registros);
        }

        public async Task<CategoriaDto> CrearAsync(CategoriaCrearDto dto)
        {
            var siExiste = await _repository.ExisteNombreAsync(dto.NombreCategoria);
            if (siExiste) throw new InvalidOperationException($"Ya existe un registro con el nombre:'{dto.NombreCategoria}'");

            var registro = _mapper.Map<Categoria>(dto);
            await _repository.CrearAsync(registro);

            return _mapper.Map<CategoriaDto>(registro);

        }

        

        public async Task EliminarAsync(int id)
        {
            var registro = await _repository.ObterPorIdAsync
                
                (id);

            if (registro == null)
                throw new KeyNotFoundException("El registro no existe o fue eliminado.");

            if (registro.Peliculas.Any())
                throw new InvalidOperationException($"No se puede eliminar la categoría: '{registro.NombreCategoria}' porque tiene películas asociadas.");

            await _repository.EliminarAsync(id);

        }

        public async Task<IEnumerable<CategoriaDto>> ObtenerTodasAsync()
        {
            var registros = await _repository.ObtenerTodasAsync();
            return _mapper.Map<IEnumerable<CategoriaDto>>(registros);
        }

        public async Task<CategoriaDto?> ObterPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser un número entero mayor a cero.");

            var registro = await _repository.ObterPorIdAsync(id);

            if (registro == null)
                throw new KeyNotFoundException("El registro no existe o fue eliminado.");

            return _mapper.Map<CategoriaDto>(registro);

        }
    }
}
