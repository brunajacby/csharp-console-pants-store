using Scrypt;
using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Repositories;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Services
{
    internal class F10_UtilizadorService_Bruna
    {
        private readonly F09_UtilizadorRepository_Bruna _repository;

        public const string UsernameAdmin = "BrunaGama";
        private const string PasswordAdmin = "ChangeMe123!";

        public F10_UtilizadorService_Bruna(F09_UtilizadorRepository_Bruna repository)
        {
            _repository = repository;
        }

        public async Task CriarAdministradorAsync()
        {

            F08_Utilizador_Bruna? admin =
                await _repository.GetByUsernameAsync(UsernameAdmin);

            if (admin != null)
            {
                return;
            }

            var novoAdmin = new F08_Utilizador_Bruna
            {
                PriNome = "Bruna",
                Apelido = "Gama",
                Username = UsernameAdmin,
                Email = "bruna.gama@email.com",
                PalavraPasse = HashPasswordComSCRYPT(PasswordAdmin)
            };

            await _repository.CreateAsync(novoAdmin);

        }

        public async Task<F08_Utilizador_Bruna?> LoginAsync(string username, string password)
        {

            F08_Utilizador_Bruna? utilizador =
                await _repository.GetByUsernameAsync(username);

            if (utilizador == null)
            {
                Console.WriteLine("\"Username\" não encontrado. Acesso negado!");
                return null;
            }

            if (!CompararPasswords(password, utilizador.PalavraPasse))
            {
                Console.WriteLine("Palavra-passe incorreta. Acesso negado!");
                return null;
            }

            return utilizador;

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
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("**************************************");
            Console.WriteLine("*       Gestão de Utilizadores       *");
            Console.WriteLine("**************************************");
            Console.WriteLine("*                                    *");
            Console.WriteLine("*    A. Listar utilizadores.         *");
            Console.WriteLine("*    B. Criar utilizador.            *");
            Console.WriteLine("*    C. Alterar palavra-passe.       *");
            Console.WriteLine("*    D. Eliminar utilizador.         *");
            Console.WriteLine("*    E. Sair do Menu.                *");
            Console.WriteLine("*                                    *");
            Console.WriteLine("**************************************");
            Console.WriteLine();

        }

        private static char ObtemEscolha(char escolha, char escolhaPredefinida)
        {

            Console.Write("Qual é a sua escolha (A-E)? [A] ");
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
                        await ListarUtilizadoresAsync(); break;
                    case 'B':
                        await CriarUtilizadorAsync(); break;
                    case 'C':
                        await AlterarPasswordAsync(); break;
                    case 'D':
                        await EliminarUtilizadorAsync(); break;
                    case 'E':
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

        private async Task ListarUtilizadoresAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=        Listagem de Utilizadores      =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            List<F08_Utilizador_Bruna> utilizadores =
                await _repository.GetAllAsync();

            if (utilizadores.Count == 0)
            {
                Console.WriteLine("Não existem utilizadores na base de dados!");
                Pausa();
                return;
            }

            foreach (F08_Utilizador_Bruna utilizador in utilizadores)
            {

                Views.F11_UtilizadorView_Bruna.MostraUtilizador(utilizador);
            }

            Console.WriteLine();
            Console.WriteLine($"Total de utilizadores: {utilizadores.Count}.");
            Pausa();

        }

        private async Task CriarUtilizadorAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=            Criar Utilizador          =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.Write("Qual o nome do novo utilizador? ");
            string? priNome = Console.ReadLine();

            Console.Write("Qual o apelido do novo utilizador? ");
            string? apelido = Console.ReadLine();

            Console.Write("Qual o username do novo utilizador? ");
            string? username = Console.ReadLine();

            Console.Write("Qual é a palavra-passe do novo utilizador? ");
            string? palavraPasse = Console.ReadLine();

            Console.Write("Qual o email do novo utilizador? ");
            string? email = Console.ReadLine();

            if (string.IsNullOrEmpty(priNome) || string.IsNullOrEmpty(apelido)
                || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(palavraPasse)
                || string.IsNullOrEmpty(email))
            {
                Console.WriteLine("Não inseriu pelo menos um dos valores pedidos!");
                Pausa();
                return;
            }

            F08_Utilizador_Bruna? utilizadorExistente =
                await _repository.GetByUsernameAsync(username);

            if (utilizadorExistente != null)
            {
                Console.WriteLine();
                Console.WriteLine("Já existe um utilizador com esse username!");
                Pausa();
                return;
            }

            var utilizadorAInserir = new F08_Utilizador_Bruna
            {
                PriNome = priNome,
                Apelido = apelido,
                Username = username,
                Email = email,
                PalavraPasse = HashPasswordComSCRYPT(palavraPasse)
            };

            bool conseguiuInserir =
                await _repository.CreateAsync(utilizadorAInserir);

            Console.WriteLine(
                conseguiuInserir
                ? "Utilizador criado com sucesso!"
                : "Não foi possível criar o utilizador!");
            Pausa();

        }

        private async Task AlterarPasswordAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=         Alterar Palavra-Passe        =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.Write("Qual o ID do utilizador a atualizar? ");

            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine();
                Console.WriteLine("ID inválido. Não forneceu um valor inteiro!");
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return;
            }

            F08_Utilizador_Bruna? utilizador =
                await _repository.GetByIdAsync(userId);

            Console.WriteLine();

            if (utilizador == null)
            {
                Console.WriteLine($"Utilizador com ID {userId} não encontrado.");
                Console.WriteLine();
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return;
            }

            Views.F11_UtilizadorView_Bruna.MostraUtilizador(utilizador);
            Console.WriteLine();

            Console.Write("Qual é a nova palavra-passe do utilizador? ");
            string? novaPassword = Console.ReadLine();

            if (string.IsNullOrEmpty(novaPassword))
            {
                Console.WriteLine("Não inseriu a nova palavra-passe!");
                Console.WriteLine("A operação de atualização foi cancelada.");
                Pausa();
                return;
            }

            bool conseguiAtualizar =
                await _repository.UpdatePasswordByIdAsync(userId,
                    HashPasswordComSCRYPT(novaPassword));

            Console.WriteLine();

            Console.WriteLine(
                conseguiAtualizar ?
                "Utilizador atualizado com sucesso!" :
                "Não foi possível atualizar o utilizador!");
            Console.WriteLine("Operação de atualização concluída!");
            Pausa();

        }

        private async Task EliminarUtilizadorAsync()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("=          Eliminar Utilizador         =");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.Write("Insira o ID do utilizador a apagar: ");

            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("ID inválido. Por favor, insira um número inteiro.");
                Pausa();
                return;
            }

            Console.WriteLine();

            F08_Utilizador_Bruna? utilizadorAEliminar =
                await _repository.GetByIdAsync(userId);

            if (utilizadorAEliminar == null)
            {
                Console.WriteLine($"Utilizador com ID {userId} não encontrado.");
                Console.WriteLine("Operação de eliminação de utilizador cancelada!");
                Pausa();
                return;
            }

            Views.F11_UtilizadorView_Bruna.MostraUtilizador(utilizadorAEliminar);

            if (utilizadorAEliminar.Username == UsernameAdmin)
            {
                Console.WriteLine();
                Console.WriteLine("O utilizador administrador não pode ser eliminado!");
                Pausa();
                return;
            }

            Console.WriteLine();
            Console.Write($"Tem a certeza que quer apagar o utilizador "
                + $"com ID {userId} (S/N) [N]? ");
            string? resposta = Console.ReadLine();

            if (string.IsNullOrEmpty(resposta))
            {
                resposta = "n";
            }

            if (resposta.ToLower() == "s")
            {
                bool conseguiApagar = await _repository.DeleteByIdAsync(userId);

                Console.WriteLine();
                Console.WriteLine(
                    conseguiApagar ?
                    "Utilizador apagado com sucesso!" :
                    "Não foi possível apagar o utilizador!");
            }

            Console.WriteLine();
            Console.WriteLine("Operação de eliminação de utilizador concluída.");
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
            Console.WriteLine("As escolhas válidas vão de A a E!");
            Pausa();

        }

        private static string HashPasswordComSCRYPT(string password)
        {
            int N = 16384;
            int r = 8;
            int p = 1;

            ScryptEncoder encoderScrypt = new ScryptEncoder(N, r, p);

            string hashedPassword = encoderScrypt.Encode(password);

            return hashedPassword;
        }

        private static bool CompararPasswords(string passwordLogin, string hashedPasswordBD)
        {

            int N = 16384;
            int r = 8;
            int p = 1;

            ScryptEncoder encoderScrypt = new ScryptEncoder(N, r, p);

            return encoderScrypt.Compare(passwordLogin, hashedPasswordBD);
        }

        public static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Prima <ENTER> para continuar ... ");
            Console.ReadKey();
        }

        public void Despedida()
        {
            Console.WriteLine();
            Console.WriteLine("Obrigado por ter usado o programa!");
            Console.WriteLine("Programa terminado!"); 

        }

    }
}