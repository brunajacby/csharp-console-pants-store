using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Views
{
    internal class F11_UtilizadorView_Bruna
    {

        public static void MostraUtilizador(F08_Utilizador_Bruna utilizador)
        {
            Console.WriteLine($"ID: {utilizador.UserId}, Nome: {utilizador.PriNome}, "
                + $"Apelido: {utilizador.Apelido}, Username: {utilizador.Username}, "
                + $"Email: {utilizador.Email}");

        }

    }
}