using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Database;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Repositories
{
    internal class F04_CalcaRepository_Bruna
    {

        public async Task<bool> CreateAsync(F03_Calca_Bruna calca)
        {

            const string comandoSQL = """
                INSERT INTO Calcas
                (
                  Designacao,
                  NumUnidades,
                  Preco,
                  Marca,
                  Tamanho,
                  Cor,
                  Tecido
                )
                VALUES
                (
                  @designacao,
                  @unidades,
                  @preco,
                  @marca,
                  @tamanho,
                  @cor,
                  @tecido
                );

                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@designacao", calca.Designacao);
            command.Parameters.AddWithValue("@unidades", calca.NumUnidades);
            command.Parameters.AddWithValue("@preco", calca.Preco);
            command.Parameters.AddWithValue("@marca", calca.Marca);
            command.Parameters.AddWithValue("@tamanho", calca.Tamanho);
            command.Parameters.AddWithValue("@cor", calca.Cor);
            command.Parameters.AddWithValue("@tecido", calca.Tecido);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

        public async Task<List<F03_Calca_Bruna>> GetAllAsync()
        {

            const string comandoSQL = """
                SELECT
                   CodProduto,
                   Designacao,
                   NumUnidades,
                   Preco,
                   Marca,
                   Tamanho,
                   Cor,
                   Tecido
                FROM Calcas
                ORDER BY Designacao;
                """;

            var calcas = new List<F03_Calca_Bruna>();

            await using var conexao =
                F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            await using var reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {

                calcas.Add(new F03_Calca_Bruna
                {
                    CodProduto = reader.GetInt32(reader.GetOrdinal("CodProduto")),

                    Designacao = reader.GetString(reader.GetOrdinal("Designacao")),

                    NumUnidades = reader.GetInt32(reader.GetOrdinal("NumUnidades")),

                    Preco = (float)reader.GetDouble(reader.GetOrdinal("Preco")),

                    Marca = reader.GetString(reader.GetOrdinal("Marca")),

                    Tamanho = reader.GetString(reader.GetOrdinal("Tamanho")),

                    Cor = reader.GetString(reader.GetOrdinal("Cor")),

                    Tecido = reader.GetString(reader.GetOrdinal("Tecido"))

                });

            }

            return calcas;

        }

        public async Task<F03_Calca_Bruna?> GetByNameAsync(string designacao)
        {

            const string comandoSQL = """
                SELECT TOP 1
                   CodProduto,
                   Designacao,
                   NumUnidades,
                   Preco,
                   Marca,
                   Tamanho,
                   Cor,
                   Tecido
                FROM Calcas
                WHERE Designacao = @designacao;
                """;

            await using var conexao =
                F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);
            command.Parameters.AddWithValue("@designacao", designacao);

            await using var reader =
                await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            return new F03_Calca_Bruna
            {
                CodProduto = reader.GetInt32(reader.GetOrdinal("CodProduto")),

                Designacao = reader.GetString(reader.GetOrdinal("Designacao")),

                NumUnidades = reader.GetInt32(reader.GetOrdinal("NumUnidades")),

                Preco = (float)reader.GetDouble(reader.GetOrdinal("Preco")),

                Marca = reader.GetString(reader.GetOrdinal("Marca")),

                Tamanho = reader.GetString(reader.GetOrdinal("Tamanho")),

                Cor = reader.GetString(reader.GetOrdinal("Cor")),

                Tecido = reader.GetString(reader.GetOrdinal("Tecido"))
            };

        }

        public async Task<bool> UpdatePrecoAsync(int codProduto, float novoPreco)
        {

            const string comandoSQL = """
                UPDATE Calcas
                SET
                  Preco = @novoPreco
                WHERE CodProduto = @codProduto;
                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@novoPreco", novoPreco);
            command.Parameters.AddWithValue("@codProduto", codProduto);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

        public async Task<bool> UpdateUnidadesAsync(int codProduto, int novasUnidades)
        {

            const string comandoSQL = """
                UPDATE Calcas
                SET
                  NumUnidades = @novasUnidades
                WHERE CodProduto = @codProduto;
                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@novasUnidades", novasUnidades);
            command.Parameters.AddWithValue("@codProduto", codProduto);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

        public async Task<bool> DeleteByNameAsync(string designacao)
        {

            const string comandoSQL = """
                DELETE FROM Calcas
                WHERE Designacao = @designacao;
                """;

            await using var conexao = F02_DatabaseConnection_Bruna.CreateConnection();

            await conexao.OpenAsync();

            await using var command =
                new SqlCommand(comandoSQL, conexao);

            command.Parameters.AddWithValue("@designacao", designacao);

            int numLinhasAfetadas = await command.ExecuteNonQueryAsync();

            return numLinhasAfetadas > 0;

        }

    }
}