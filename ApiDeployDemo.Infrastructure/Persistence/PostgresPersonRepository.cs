using ApiDeployDemo.Application.Ports;
using ApiDeployDemo.Domain.Entities;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiDeployDemo.Infrastructure.Persistence
{
    public class PostgresPersonRepository : IPersonRepository
    {
        private readonly string _connectionString;

        public PostgresPersonRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            const string sql = """
            SELECT id, nombre, apellido
            FROM persona
            WHERE id = @id
            """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", id);

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Person(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2)
            );
        }
    }
}
