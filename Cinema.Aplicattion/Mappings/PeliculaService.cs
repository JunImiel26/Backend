using AutoMapper;
using Cinema.Aplicattion.DTos.Pelicula;
using Cinema.Aplicattion.Interface.Repository;
using Cinema.Aplicattion.Interface.Service;
using Cinema.Domain.Entities;


namespace Cinema.Aplicattion.Mappings
{
    public class PeliculaService : IPeliculaService
    {
        private readonly IPeliculaRepository _repository;
        private readonly IMapper _mapper;

        public PeliculaService(IPeliculaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PeliculaDto> ActualizarAsync(int id, PeliculaActualizarDto dto)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);
            if (registro == null) throw new Exception("Película no encontrada");

            // (Opcional) Validar duplicado por título si cambia
            var nuevoTitulo = dto.Titulo.Trim();

            if (!string.Equals(registro.Titulo.Trim(), nuevoTitulo, StringComparison.OrdinalIgnoreCase))
            {
                var existe = await _repository.ExisteTituloAsync(nuevoTitulo);
                if (existe)
                    throw new InvalidOperationException($"Ya existe una película con el título: '{dto.Titulo}'");
            }

            _mapper.Map(dto, registro);
            await _repository.ActualizarAsync(registro);

            return _mapper.Map<PeliculaDto>(registro);
        }

        public async Task<IEnumerable<PeliculaDto>> BuscarPeliculaAsync(string titulo)
        {
            var registros = await _repository.BuscarPeliculaAsync(titulo);
            return _mapper.Map<IEnumerable<PeliculaDto>>(registros);
        }

        public async Task<PeliculaDto> CrearAsync(PeliculaCrearDto dto)
        {
            var existe = await _repository.ExisteTituloAsync(dto.Titulo);
            if (existe)
                throw new InvalidOperationException($"Ya existe una película con el título: '{dto.Titulo}'");

            var registro = _mapper.Map<Pelicula>(dto);
            await _repository.CrearAsync(registro);

            return _mapper.Map<PeliculaDto>(registro);
        }

        public async Task EliminarAsync(int id)
        {
            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null)
                throw new KeyNotFoundException("La película no existe o ya fue eliminada.");

            await _repository.EliminarAsync(id);
        }

        public async Task<IEnumerable<PeliculaDto>> ObtenerTodasAsync()
        {
            var registros = await _repository.ObtenerTodosAsync();
            return _mapper.Map<IEnumerable<PeliculaDto>>(registros);
        }

        public async Task<PeliculaDto?> ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a cero.");

            var registro = await _repository.ObtenerPorIdAsync(id);

            if (registro == null)
                throw new KeyNotFoundException("La película no existe.");

            return _mapper.Map<PeliculaDto>(registro);
        }
    }
}
