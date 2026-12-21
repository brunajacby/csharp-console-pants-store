using System;
using System.Collections.Generic;
using System.Text;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Models
{
    internal class F03_Calca_Bruna
    {

        public int CodProduto { get; set; }

        public string Designacao { get; set; } = string.Empty;

        public int NumUnidades { get; set; }

        public float Preco { get; set; }

        public string Marca { get; set; } = string.Empty;

        public string Tamanho { get; set; } = string.Empty;

        public string Cor { get; set; } = string.Empty;

        public string Tecido { get; set; } = string.Empty;


        public override string ToString()
        {

            return $"Código: {CodProduto},\n" +
                   $"Designação: {Designacao},\n" +
                   $"Unidades: {NumUnidades},\n" +
                   $"Preço: {Preco:F2} €,\n" +
                   $"Marca: {Marca},\n" +
                   $"Tamanho: {Tamanho},\n" +
                   $"Cor: {Cor},\n" +
                   $"Tecido: {Tecido}.";

        }

    }
}