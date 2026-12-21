using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Repositories;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Validation;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Services
{
    internal class F06_CalcaService_Bruna
    {
        private readonly F04_CalcaRepository_Bruna _repository;

        public F06_CalcaService_Bruna(F04_CalcaRepository_Bruna repository)
        {
            _repository = repository;
        }

        public async Task CicloPrincipalAsync()
        {
            char escolha = '\0';
            bool queroSair = false;

            do
            {
                Console.Clear();
                MostraMenu();

                escolha = ObtemEscolha(escolha, 'A');

                queroSair = await ProcessaEscolha(escolha, queroSair);

            } while (!queroSair);

        }

        private static void MostraMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("**************************************");
            Console.WriteLine("*     Gestão de Inventário - Calças  *");
            Console.WriteLine("**************************************");
            Console.WriteLine("*                                    *");
            Console.WriteLine("*    A. Listar produtos.             *");
            Console.WriteLine("*    B. Inserir produto.             *");
            Console.WriteLine("*    C. Alterar preço.               *");
            Console.WriteLine("*    D. Registar venda.              *");
            Console.WriteLine("*    E. Registar reposição.          *");
            Console.WriteLine("*    F. Eliminar produto.            *");
            Console.WriteLine("*    G. Sair do Menu.                *");
            Console.WriteLine("*                                    *");
            Console.WriteLine("**************************************");
            Console.WriteLine();

        }

        private static char ObtemEscolha(char escolha, char escolhaPredefinida)
        {

            Console.Write("Qual é a sua escolha (A-G)? [A] ");
            string? resposta = Console.ReadLine();

            if (string.IsNullOrEmpty(resposta))
            {
                escolha = escolhaPredefinida;
            }
            else
            {
                resposta = resposta.ToUpper();
                escolha = resposta[0];
            }

            return escolha;
        }

        private async Task<bool> ProcessaEscolha(char escolha,
            bool queroSair)
        {
            try
            {
                switch (escolha)
                {
                    case 'A':
                        await ListarCalcasAsync(); break;
                    case 'B':
                        await InserirCalcaAsync(); break;
                    case 'C':
                        await AlterarPrecoAsync(); break;
                    case 'D':
                        await RegistarVendaAsync(); break;
                    case 'E':
                        await RegistarReposicaoAsync(); break;
                    case 'F':
                        await EliminarCalcaAsync(); break;
                    case 'G':
                        queroSair = SairDoMenu(queroSair); break;
                    default:
                        EscolhaInvalida(); break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine();
                Console.WriteLine("Erro durante o acesso à base de dados!");
                Console.WriteLine("Detalhes" + e.Message);
                Pausa();

            }
            return queroSair;

        }

        private async Task ListarCalcasAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=          Listagem de Produtos        =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            List<F03_Calca_Bruna> calcas =
                await _repository.GetAllAsync();

            if (calcas.Count == 0)
            {
                Console.WriteLine("Não existem produtos na base de dados!");
                Pausa();
                return;
            }

            foreach (F03_Calca_Bruna calca in calcas)
            {

                Views.F07_CalcaView_Bruna.MostraCalca(calca);
            }

            Console.WriteLine();
            Console.WriteLine($"Total de produtos: {calcas.Count}.");
            Pausa();

        }

        private async Task InserirCalcaAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=             Inserir Produto          =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string designacao =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Designação do produto: ", 30);

            int unidades =
                F05_InputValidator_Bruna.GetAndValidateNonNegativeInteger(
                    "Número de unidades: ");

            float preco =
                F05_InputValidator_Bruna.GetAndValidateNonNegativeFloat(
                    "Preço do produto: ");

            string marca =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Marca: ", 30, 2);

            string tamanho =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Tamanho: ", 5, 1);

            string cor =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Cor: ", 20);

            string tecido =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Tecido: ", 20);

            var calcaAInserir = new F03_Calca_Bruna
            {
                Designacao = designacao,
                NumUnidades = unidades,
                Preco = preco,
                Marca = marca,
                Tamanho = tamanho,
                Cor = cor,
                Tecido = tecido
            };

            F03_Calca_Bruna? calcaExistente =
                await _repository.GetByNameAsync(designacao);

            if (calcaExistente != null)
            {
                Console.WriteLine();
                Console.WriteLine("Já existe um produto com essa designação!");
                Pausa();
                return;
            }

            bool conseguiuInserir =
                await _repository.CreateAsync(calcaAInserir);

            Console.WriteLine(
                conseguiuInserir
                ? "Produto inserido com sucesso!"
                : "Não foi possível inserir o produto!");
            Pausa();

        }

        private async Task AlterarPrecoAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=             Alterar Preço            =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string designacao =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Designação do produto: ", 30);

            F03_Calca_Bruna? calca =
                await _repository.GetByNameAsync(designacao);

            Console.WriteLine();

            if (calca == null)
            {
                Console.WriteLine("Produto não encontrado na base de dados!");
                Pausa();
                return;
            }

            Console.WriteLine("Dados atuais do produto: ");
            Views.F07_CalcaView_Bruna.MostraCalca(calca);
            Console.WriteLine();

            float novoPreco =
                F05_InputValidator_Bruna.GetAndValidateNonNegativeFloat(
                    "Novo preço do produto: ");

            bool conseguiAtualizar =
                await _repository.UpdatePrecoAsync(calca.CodProduto, novoPreco);

            Console.WriteLine();

            Console.WriteLine(
                conseguiAtualizar ?
                "Preço alterado com sucesso!" :
                "Não foi possível alterar o preço!");
            Pausa();

        }

        private async Task RegistarVendaAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=             Registar Venda           =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string designacao =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Designação do produto: ", 30);

            F03_Calca_Bruna? calca =
                await _repository.GetByNameAsync(designacao);

            Console.WriteLine();

            if (calca == null)
            {
                Console.WriteLine("Produto não encontrado na base de dados!");
                Pausa();
                return;
            }

            Console.WriteLine("Dados atuais do produto: ");
            Views.F07_CalcaView_Bruna.MostraCalca(calca);
            Console.WriteLine();

            int unidadesVendidas =
                F05_InputValidator_Bruna.GetAndValidateNonNegativeInteger(
                    "Número de unidades vendidas: ");

            if (unidadesVendidas > calca.NumUnidades)
            {
                Console.WriteLine();
                Console.WriteLine("Não existem unidades suficientes em stock!");
                Pausa();
                return;
            }

            int novasUnidades = calca.NumUnidades - unidadesVendidas;

            bool conseguiAtualizar =
                await _repository.UpdateUnidadesAsync(calca.CodProduto, novasUnidades);

            Console.WriteLine();

            Console.WriteLine(
                conseguiAtualizar ?
                $"Venda registada com sucesso! Unidades em stock: {novasUnidades}." :
                "Não foi possível registar a venda!");
            Pausa();

        }

        private async Task RegistarReposicaoAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=           Registar Reposição         =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string designacao =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Designação do produto: ", 30);

            F03_Calca_Bruna? calca =
                await _repository.GetByNameAsync(designacao);

            Console.WriteLine();

            if (calca == null)
            {
                Console.WriteLine("Produto não encontrado na base de dados!");
                Pausa();
                return;
            }

            Console.WriteLine("Dados atuais do produto: ");
            Views.F07_CalcaView_Bruna.MostraCalca(calca);
            Console.WriteLine();

            int unidadesRepostas =
                F05_InputValidator_Bruna.GetAndValidateNonNegativeInteger(
                    "Número de unidades repostas: ");

            int novasUnidades = calca.NumUnidades + unidadesRepostas;

            bool conseguiAtualizar =
                await _repository.UpdateUnidadesAsync(calca.CodProduto, novasUnidades);

            Console.WriteLine();

            Console.WriteLine(
                conseguiAtualizar ?
                $"Reposição registada com sucesso! Unidades em stock: {novasUnidades}." :
                "Não foi possível registar a reposição!");
            Pausa();

        }

        private async Task EliminarCalcaAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=           Eliminar Produto           =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            string designacaoEliminar =
                F05_InputValidator_Bruna.GetAndValidateRequiredString(
                    "Designação do produto a eliminar: ", 30);

            F03_Calca_Bruna? calcaAEliminar =
                await _repository.GetByNameAsync(designacaoEliminar);

            Console.WriteLine();

            if (calcaAEliminar == null)
            {
                Console.WriteLine("Produto não encontrado na base de dados!");
                Pausa();
                return;
            }

            Console.WriteLine("Dados atuais do produto: ");
            Views.F07_CalcaView_Bruna.MostraCalca(calcaAEliminar);

            Console.WriteLine();
            Console.Write("Tem a certeza que pretende eliminar este produto (S/N)? [N] ");
            string confirmacao = Console.ReadLine() ?? string.Empty;

            if (!string.IsNullOrEmpty(confirmacao))
            {

                confirmacao = confirmacao.Trim().ToUpperInvariant();
                if (confirmacao[0] != 'S')
                {
                    Console.WriteLine("Operação de eliminação cancelada!");
                    Pausa();
                    return;
                }
                else
                {
                    bool conseguiApagar = await _repository.DeleteByNameAsync(designacaoEliminar);
                    Console.WriteLine(
                        conseguiApagar ?
                        "Produto eliminado com sucesso!" :
                        "Não foi possível eliminar o produto selecionado!");
                    Pausa();
                    return;
                }
            }

            Console.WriteLine("Operação de eliminação cancelada!");
            Pausa();

        }

        private static bool SairDoMenu(bool queroSair)
        {

            Console.Write("Tem a certeza que quer sair (S/N)? [N] ");
            string resposta = Console.ReadLine() ?? string.Empty;

            if (!string.IsNullOrEmpty(resposta)
                && resposta.ToLower()[0] == 's')
            {
                queroSair = true;
            }

            return queroSair;

        }

        private static void EscolhaInvalida()
        {

            Console.WriteLine("Escolha inválida!");
            Console.WriteLine("As escolhas válidas vão de A a G!");
            Pausa();

        }

        private static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Prima <ENTER> para continuar ... ");
            Console.ReadKey();
        }

    }
}