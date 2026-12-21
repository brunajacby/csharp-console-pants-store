using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Repositories;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Services;

Console.OutputEncoding = Encoding.UTF8;

F04_CalcaRepository_Bruna repositorioCalca =
    new F04_CalcaRepository_Bruna();

F06_CalcaService_Bruna servicoCalca =
    new F06_CalcaService_Bruna(repositorioCalca);

F09_UtilizadorRepository_Bruna repositorioUtilizador =
    new F09_UtilizadorRepository_Bruna();

F10_UtilizadorService_Bruna servicoUtilizador =
    new F10_UtilizadorService_Bruna(repositorioUtilizador);

await servicoUtilizador.CriarAdministradorAsync();

while (true)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.BackgroundColor = ConsoleColor.Black;
    Console.WriteLine("**************************************");
    Console.WriteLine("*              Login                 *");
    Console.WriteLine("**************************************");
    Console.WriteLine("*   (Username \"0\" para sair)         *");
    Console.WriteLine("**************************************");
    Console.WriteLine();

    Console.Write("Username: ");
    string username = (Console.ReadLine() ?? string.Empty).Trim();

    if (username == "0")
    {
        break;
    }

    Console.Write("Palavra-passe: ");
    string password = Console.ReadLine() ?? string.Empty;

    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
    {
        Console.WriteLine();
        Console.WriteLine("Não inseriu as credenciais completas!");
        F10_UtilizadorService_Bruna.Pausa();
        continue;
    }

    Console.WriteLine();
    F08_Utilizador_Bruna? utilizador =
        await servicoUtilizador.LoginAsync(username, password);

    if (utilizador == null)
    {
        F10_UtilizadorService_Bruna.Pausa();
        continue;
    }

    if (utilizador.Username == F10_UtilizadorService_Bruna.UsernameAdmin)
    {
        await servicoUtilizador.CicloPrincipalAsync();
    }
    else
    {
        await servicoCalca.CicloPrincipalAsync();
    }

}

servicoUtilizador.Despedida();