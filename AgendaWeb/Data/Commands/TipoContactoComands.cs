using AgendaWeb.Data.Entities;
using Microsoft.Data.SqlClient;

namespace AgendaWeb.Data.Commands
{
    public class TipoContactoComands
    {
        private readonly SQLServer _sqlServer;

        public TipoContactoComands(SQLServer sqlServer)
        {
            _sqlServer = sqlServer;
        }

        public async Task<int> InsertarAsync(TipoContacto tipoContacto)
        {
            string query = "INSERT INTO TiposContacto (Nombre) " +
                           "VALUES (@Nombre)";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Nombre", tipoContacto.Nombre)
            };
            return await _sqlServer.NonQueryAsync(query, parameters);
        }

        public async Task<int> EliminarAsync(int id)
        {
            string query = "DELETE FROM TiposContacto WHERE Id = @Id";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            return await _sqlServer.NonQueryAsync(query, parameters);
        }

        public async Task<int> ActualizarAsync(int id, TipoContacto tipoContacto)
        {
            string query = "UPDATE TiposContacto " +
                           "SET Nombre = @Nombre " +
                           "WHERE Id = @Id";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
                new SqlParameter("@Nombre", tipoContacto.Nombre)
            };
            return await _sqlServer.NonQueryAsync(query, parameters);
        }

        public async Task<List<TipoContacto>> ObtenerTodosAsync()
        {
            string query = "SELECT Id, Nombre " +
                           "FROM TiposContacto " +
                           "ORDER BY Nombre";
            return await _sqlServer.ReaderListAsync<TipoContacto>(query);
        }
    }
}
