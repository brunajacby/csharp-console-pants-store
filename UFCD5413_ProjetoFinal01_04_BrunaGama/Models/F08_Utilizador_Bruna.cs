using System;
using System.Collections.Generic;
using System.Text;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Models
{
    internal class F08_Utilizador_Bruna
    {

        public int UserId { get; set; }

        public string PriNome { get; set; } = string.Empty;

        public string Apelido { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PalavraPasse { get; set; } = string.Empty;


        public override string ToString()
        {

            return $"ID: {UserId},\n" +
                   $"Nome: {PriNome},\n" +
                   $"Apelido: {Apelido},\n" +
                   $"Username: {Username},\n" +
                   $"Email: {Email}.";

        }

    }
}