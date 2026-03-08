using Microsoft.Data.SqlClient;
using Nomina.Entidades.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Dapper;

namespace Nomina.Datos.Auth
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Usuario> ObtenerUsuarioPorNombreAsync(string username)
        {
            using var db = new SqlConnection(_connectionString);

            //QueryFirstOrDefaultAsync es un método de Dapper
            var result = await db.QueryFirstOrDefaultAsync<Usuario>(
                "seg.pa_Usuario_ObtenerPorNombre",
                new { username = username },
                commandType: CommandType.StoredProcedure
                );

            return result;

        }

        public async Task<int> RegistrarUsuarioAsync(Usuario usuario)
        {
            using var conn = new SqlConnection(_connectionString);

            var parametros = new
            {
                username = usuario.Username,
                pass = usuario.Passwd,
                salt = usuario.Salt,
                nombreCompleto = usuario.NombreCompleto,
                email = usuario.Email
            };

            return await conn.ExecuteScalarAsync<int>(
                "seg.pa_Usuario_Alta",
                parametros,
                commandType: CommandType.StoredProcedure
                );
        }
    }
}
