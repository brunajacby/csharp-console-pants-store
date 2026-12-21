using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Database;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Repositories
{
    internal class F09_UtilizadorRepository_Bruna
    {

        public async Task<bool> CreateAsync(F08_Utilizador_Bruna utilizador)
        {

            const string comandoSQL = """
                INSERT INTO Utilizador
                (
                  priNome,
                  Apelido,
                  username,
                  email,
                  palavra_passe
                )
                VALUES
                (
                  @priNome,
                  @Apelido,
                  @username,
                  @email,
                  @palavra_passe
                );

                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@priNome", utilizador.PriNome);
            command.Parameters.AddWithValue("@Apelido", utilizador.Apelido);
            command.Parameters.AddWithValue("@username", utilizador.Username);
            command.Parameters.AddWithValue("@email", utilizador.Email);
            command.Parameters.AddWithValue("@palavra_passe", utilizador.PalavraPasse);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

        public async Task<List<F08_Utilizador_Bruna>> GetAllAsync()
        {

            const string comandoSQL = """
                SELECT
                   userId,
                   priNome,
                   Apelido,
                   username,
                   email,
                   palavra_passe
                FROM Utilizador
                ORDER BY userId;
                """;

            var utilizadores = new List<F08_Utilizador_Bruna>();

            await using var conexao =
                F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            await using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {

                utilizadores.Add(new F08_Utilizador_Bruna
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("userId")),

                    PriNome = reader.GetString(reader.GetOrdinal("priNome")),

                    Apelido = reader.GetString(reader.GetOrdinal("Apelido")),

                    Username = reader.GetString(reader.GetOrdinal("username")),

                    Email = reader.GetString(reader.GetOrdinal("email")),

                    PalavraPasse = reader.GetString(reader.GetOrdinal("palavra_passe"))

                });

            }

            return utilizadores;

        }

        public async Task<F08_Utilizador_Bruna?> GetByIdAsync(int userId)
        {

            const string comandoSQL = """
                SELECT TOP 1
                   userId,
                   priNome,
                   Apelido,
                   username,
                   email,
                   palavra_passe
                FROM Utilizador
                WHERE userId = @userId;
                """;

            await using var conexao =
                F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);
            command.Parameters.AddWithValue("@userId", userId);

            await using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new F08_Utilizador_Bruna
            {
                UserId = reader.GetInt32(reader.GetOrdinal("userId")),

                PriNome = reader.GetString(reader.GetOrdinal("priNome")),

                Apelido = reader.GetString(reader.GetOrdinal("Apelido")),

                Username = reader.GetString(reader.GetOrdinal("username")),

                Email = reader.GetString(reader.GetOrdinal("email")),

                PalavraPasse = reader.GetString(reader.GetOrdinal("palavra_passe"))
            };

        }

        public async Task<F08_Utilizador_Bruna?> GetByUsernameAsync(string username)
        {

            const string comandoSQL = """
                SELECT TOP 1
                   userId,
                   priNome,
                   Apelido,
                   username,
                   email,
                   palavra_passe
                FROM Utilizador
                WHERE username = @username;
                """;

            await using var conexao =
                F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);
            command.Parameters.AddWithValue("@username", username);

            await using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new F08_Utilizador_Bruna
            {
                UserId = reader.GetInt32(reader.GetOrdinal("userId")),

                PriNome = reader.GetString(reader.GetOrdinal("priNome")),

                Apelido = reader.GetString(reader.GetOrdinal("Apelido")),

                Username = reader.GetString(reader.GetOrdinal("username")),

                Email = reader.GetString(reader.GetOrdinal("email")),

                PalavraPasse = reader.GetString(reader.GetOrdinal("palavra_passe"))
            };

        }

        public async Task<bool> UpdatePasswordByIdAsync(int userId, string novaPalavraPasse)
        {

            const string comandoSQL = """
                UPDATE Utilizador
                SET
                  palavra_passe = @novaPalavraPasse
                WHERE userId = @userId;
                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@novaPalavraPasse", novaPalavraPasse);
            command.Parameters.AddWithValue("@userId", userId);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

        public async Task<bool> DeleteByIdAsync(int userId)
        {

            const string comandoSQL = """
                DELETE FROM Utilizador
                WHERE userId = @userId;
                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@userId", userId);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

    }
}