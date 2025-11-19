using System;
using System.Collections.Generic;
using System.Linq;
using EstoqueConsole.Modelo;

namespace EstoqueConsole.Servico
{
    public class InventarioServico
    {
        private List<Produto> _produtos;
        private List<Movimento> _movimentos;
        private int _proximoIdProduto = 1;
        private int _proximoIdMovimento = 1;
        private readonly CsvArmazenamento _armazenamento;

        public InventarioServico(CsvArmazenamento armazenamento = null)
        {
            _armazenamento = armazenamento ?? new CsvArmazenamento();
            CarregarDados();
        }

        private void CarregarDados()
        {
            _produtos = _armazenamento.CarregarProdutos();
            _movimentos = _armazenamento.CarregarMovimentos();

            // Determinar próximos IDs
            if (_produtos.Any())
                _proximoIdProduto = _produtos.Max(p => p.Id) + 1;

            if (_movimentos.Any())
                _proximoIdMovimento = _movimentos.Max(m => m.Id) + 1;
        }

        public void LoadAll()
        {
            CarregarDados();
        }

        public void SaveAll()
        {
            _armazenamento.SalvarProdutos(_produtos);
            _armazenamento.SalvarMovimentos(_movimentos);
        }

        // Operações de Produto
        public List<Produto> ListarProdutos() => new List<Produto>(_produtos);

        public void CriarProduto(string nome, string categoria, int estoqueMinimo)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto é obrigatório.");

            if (estoqueMinimo < 0)
                throw new ArgumentException("Estoque mínimo deve ser maior ou igual a zero.");

            // Verificar se já existe produto com o mesmo nome
            if (_produtos.Any(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Já existe um produto com este nome.");

            var produto = new Produto(
                _proximoIdProduto++,
                nome,
                categoria,
                estoqueMinimo,
                0 // Saldo inicial
            );

            _produtos.Add(produto);
        }

        public void AtualizarProduto(int id, string nome, string categoria, int estoqueMinimo)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == default)
                throw new KeyNotFoundException("Produto não encontrado.");

            // Validações
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do produto é obrigatório.");

            if (estoqueMinimo < 0)
                throw new ArgumentException("Estoque mínimo deve ser maior ou igual a zero.");

            // Verificar se já existe outro produto com o mesmo nome
            if (_produtos.Any(p => p.Id != id && p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Já existe um produto com este nome.");

            // Criar novo produto atualizado
            var produtoAtualizado = produto with
            {
                Nome = nome,
                Categoria = categoria,
                EstoqueMinimo = estoqueMinimo
            };

            // Substituir na lista
            _produtos[_produtos.IndexOf(produto)] = produtoAtualizado;
        }

        public void RemoverProduto(int id)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == id);
            if (produto == default)
                throw new KeyNotFoundException("Produto não encontrado.");

            if (produto.Saldo > 0)
                throw new InvalidOperationException("Não é possível remover um produto com saldo em estoque.");

            _produtos.Remove(produto);
        }

        // Operações de Movimento
        public void EntradaEstoque(int produtoId, int quantidade, string observacao = "")
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");

            var produto = _produtos.FirstOrDefault(p => p.Id == produtoId);
            if (produto == default)
                throw new KeyNotFoundException("Produto não encontrado.");

            // Criar movimento de entrada
            var movimento = new Movimento(
                _proximoIdMovimento++,
                produtoId,
                TipoMovimento.ENTRADA,
                quantidade,
                DateTime.Now,
                observacao
            );

            _movimentos.Add(movimento);

            // Atualizar saldo do produto
            var produtoAtualizado = produto with { Saldo = produto.Saldo + quantidade };
            _produtos[_produtos.IndexOf(produto)] = produtoAtualizado;
        }

        public void SaidaEstoque(int produtoId, int quantidade, string observacao = "")
        {
            if (quantidade <= 0)
                throw new ArgumentException("Quantidade deve ser maior que zero.");

            var produto = _produtos.FirstOrDefault(p => p.Id == produtoId);
            if (produto == default)
                throw new KeyNotFoundException("Produto não encontrado.");

            if (produto.Saldo < quantidade)
                throw new InvalidOperationException($"Saldo insuficiente. Saldo atual: {produto.Saldo}");

            // Criar movimento de saída
            var movimento = new Movimento(
                _proximoIdMovimento++,
                produtoId,
                TipoMovimento.SAIDA,
                quantidade,
                DateTime.Now,
                observacao
            );

            _movimentos.Add(movimento);

            // Atualizar saldo do produto
            var produtoAtualizado = produto with { Saldo = produto.Saldo - quantidade };
            _produtos[_produtos.IndexOf(produto)] = produtoAtualizado;
        }

        // Relatórios
        public List<Produto> ListarAbaixoMinimo() =>
            _produtos.Where(p => p.Saldo < p.EstoqueMinimo).ToList();

        public List<Movimento> ExtratoPorProduto(int produtoId)
        {
            var produto = _produtos.FirstOrDefault(p => p.Id == produtoId);
            if (produto == default)
                throw new KeyNotFoundException("Produto não encontrado.");

            return _movimentos
                .Where(m => m.ProdutoId == produtoId)
                .OrderBy(m => m.Data)
                .ToList();
        }
    }
}