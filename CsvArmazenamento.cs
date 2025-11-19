using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EstoqueConsole.Modelo;

namespace EstoqueConsole.Servico
{
    public class CsvArmazenamento
    {
        private readonly string _caminhoData;

        public CsvArmazenamento(string caminhoData = "data")
        {
            _caminhoData = caminhoData;
            Directory.CreateDirectory(_caminhoData);
        }

        public List<Produto> CarregarProdutos()
        {
            var produtos = new List<Produto>();
            var caminhoArquivo = Path.Combine(_caminhoData, "produtos.csv");

            if (!File.Exists(caminhoArquivo)) return produtos;

            var linhas = File.ReadAllLines(caminhoArquivo).Skip(1).ToList(); // Pula o cabeçalho

            foreach (var linha in linhas)
            {
                try
                {
                    var campos = linha.Split(';');
                    if (campos.Length != 5) continue;

                    produtos.Add(new Produto(
                        int.Parse(campos[0]),
                        campos[1],
                        campos[2],
                        int.Parse(campos[3]),
                        int.Parse(campos[4])
                    ));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao processar linha de produto: {linha}. Erro: {ex.Message}");
                }
            }

            return produtos;
        }

        public List<Movimento> CarregarMovimentos()
        {
            var movimentos = new List<Movimento>();
            var caminhoArquivo = Path.Combine(_caminhoData, "movimentos.csv");

            if (!File.Exists(caminhoArquivo)) return movimentos;

            var linhas = File.ReadAllLines(caminhoArquivo).Skip(1).ToList(); // Pula o cabeçalho

            foreach (var linha in linhas)
            {
                try
                {
                    var campos = linha.Split(';');
                    if (campos.Length != 6) continue;

                    movimentos.Add(new Movimento(
                        int.Parse(campos[0]),
                        int.Parse(campos[1]),
                        Enum.Parse<TipoMovimento>(campos[2]),
                        int.Parse(campos[3]),
                        DateTime.Parse(campos[4]),
                        campos[5]
                    ));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao processar linha de movimento: {linha}. Erro: {ex.Message}");
                }
            }

            return movimentos;
        }

        public void SalvarProdutos(List<Produto> produtos)
        {
            var caminhoArquivo = Path.Combine(_caminhoData, "produtos.csv");
            var caminhoTemp = Path.Combine(_caminhoData, "produtos.tmp");

            try
            {
                // Escreve para arquivo temporário
                using (var writer = new StreamWriter(caminhoTemp, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("id;nome;categoria;estoqueMinimo;saldo");

                    foreach (var produto in produtos)
                    {
                        writer.WriteLine($"{produto.Id};{produto.Nome};{produto.Categoria};{produto.EstoqueMinimo};{produto.Saldo}");
                    }
                }

                // Substitui o arquivo original pelo temporário
                if (File.Exists(caminhoArquivo))
                    File.Delete(caminhoArquivo);

                File.Move(caminhoTemp, caminhoArquivo);
            }
            finally
            {
                // Garante que o arquivo temporário seja removido em caso de erro
                if (File.Exists(caminhoTemp))
                    File.Delete(caminhoTemp);
            }
        }

        public void SalvarMovimentos(List<Movimento> movimentos)
        {
            var caminhoArquivo = Path.Combine(_caminhoData, "movimentos.csv");
            var caminhoTemp = Path.Combine(_caminhoData, "movimentos.tmp");

            try
            {
                // Escreve para arquivo temporário
                using (var writer = new StreamWriter(caminhoTemp, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("id;produtoId;tipo;quantidade;data;observacao");

                    foreach (var movimento in movimentos)
                    {
                        writer.WriteLine($"{movimento.Id};{movimento.ProdutoId};{movimento.Tipo};{movimento.Quantidade};{movimento.Data:yyyy-MM-dd};{movimento.Observacao}");
                    }
                }

                // Substitui o arquivo original pelo temporário
                if (File.Exists(caminhoArquivo))
                    File.Delete(caminhoArquivo);

                File.Move(caminhoTemp, caminhoArquivo);
            }
            finally
            {
                // Garante que o arquivo temporário seja removido em caso de erro
                if (File.Exists(caminhoTemp))
                    File.Delete(caminhoTemp);
            }
        }
    }
}