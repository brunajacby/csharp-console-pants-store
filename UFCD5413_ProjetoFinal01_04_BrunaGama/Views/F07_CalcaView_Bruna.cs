using System;
using System.Collections.Generic;
using System.Text;
using UFCD5413_ProjetoFinal01_04_BrunaGama.Models;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Views
{
    internal class F07_CalcaView_Bruna
    {

        public static void MostraCalca(F03_Calca_Bruna calca)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Código: {calca.CodProduto}.");
            Console.WriteLine($"Designação: {calca.Designacao}.");
            Console.WriteLine($"Unidades: {calca.NumUnidades}.");
            Console.WriteLine($"Preço: {calca.Preco:F2} €.");
            Console.WriteLine($"Marca: {calca.Marca}.");
            Console.WriteLine($"Tamanho: {calca.Tamanho}.");
            Console.WriteLine($"Cor: {calca.Cor}.");
            Console.WriteLine($"Tecido: {calca.Tecido}.");
            Console.WriteLine("----------------------------------------");

        }

    }
}