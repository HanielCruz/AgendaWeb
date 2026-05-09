using AgendaWeb.Data.Commands;
using AgendaWeb.Data.DTOS;
using AgendaWeb.Data.Entities;

namespace AgendaWeb.Services
{
    public class TipoContactoServices
    {
        private readonly TipoContactoComands _command;

        public TipoContactoServices(TipoContactoComands command)
        {
            _command = command;
        }

        public async Task InsertarAsync(TipoContactoNuevo dto)
        {
            TipoContacto entity = new TipoContacto { Nombre = dto.Nombre };
            int rows = await _command.InsertarAsync(entity);
            if (rows == 0)
                throw new Exception("No se pudo insertar el tipo de contacto.");
        }

        public async Task<int> EliminarAsync(int id)
        {
            return await _command.EliminarAsync(id);
        }

        public async Task<int> ActualizarAsync(int id, TipoContactoAct dto)
        {
            TipoContacto entity = new TipoContacto { Nombre = dto.Nombre };
            return await _command.ActualizarAsync(id, entity);
        }

        public async Task<List<TipodContacto>> ObtenerTodosAsync()
        {
            List<TipoContacto> lista = await _command.ObtenerTodosAsync();
            return lista.Select(t => new TipodContacto
            {
                Id = t.Id,
                Nombre = t.Nombre
            }).ToList();
        }
    }
}
