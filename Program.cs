using System;
using System.Collections.Generic;
using EstoqueConsole.Modelo;
using EstoqueConsole.Servico;

namespace EstoqueConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            var armazenamento = new CsvArmazenamento();
            var inventario = new InventarioServico(armazenamento);

            bool executando = true;

            Console.WriteLine("===== SISTEMA DE CONTROLE DE ESTOQUE =====");

            while (executando)
            {
                ExibirMenu();
                var opcao = Console.ReadLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            ListarProdutos(inventario);
                            break;
                        case "2":
                            CadastrarProduto(inventario);
                            break;
                        case "3":
                            EditarProduto(inventario);
                            break;
                        case "4":
                            ExcluirProduto(inventario);
                            break;
                        case "5":
                            DarEntradaEstoque(inventario);
                            break;
                        case "6":
                            DarSaidaEstoque(inventario);
                            break;
                        case "7":
                            RelatorioEstoqueMinimo(inventario);
                            break;
                        case "8":
                            RelatorioExtratoProduto(inventario);
                            break;
                        case "9":
                            SalvarDados(inventario);
                            break;
                        case "0":
                            Console.WriteLine("Deseja salvar antes de sair? (S/N)");
                            if (Console.ReadLine().Trim().ToUpper() == "S")
                                SalvarDados(inventario);
                            executando = false;
                            break;
                        default:
                            Console.WriteLine("Opção inválida. Tente novamente.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();
            }

            Console.WriteLine("Sistema encerrado. Até logo!");
        }

        static void ExibirMenu()
        {
            Console.WriteLine("===== MENU PRINCIPAL =====");
            Console.WriteLine("1. Listar produtos");
            Console.WriteLine("2. Cadastrar produto");
            Console.WriteLine("3. Editar produto");
            Console.WriteLine("4. Excluir produto");
            Console.WriteLine("5. Dar ENTRADA em estoque");
            Console.WriteLine("6. Dar SAÍDA de estoque");
            Console.WriteLine("7. Relatório: Estoque abaixo do mínimo");
            Console.WriteLine("8. Relatório: Extrato de movimentos por produto");
            Console.WriteLine("9. Salvar (CSV)");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");
        }

        static void ListarProdutos(InventarioServico inventario)
        {
            Console.WriteLine("\n===== LISTA DE PRODUTOS =====");
            var produtos = inventario.ListarProdutos();

            if (!produtos.Any())
            {
                Console.WriteLine("Nenhum produto cadastrado.");
                return;
            }

            Console.WriteLine("{0,-5} {1,-25} {2,-15} {3,-15} {4,-10}", "ID", "NOME", "CATEGORIA", "EST. MÍNIMO", "SALDO");
            Console.WriteLine(new string('-', 70));

            foreach (var produto in produtos)
            {
                Console.WriteLine("{0,-5} {1,-25} {2,-15} {3,-15} {4,-10}",
                    produto.Id,
                    produto.Nome,
                    produto.Categoria,
                    produto.EstoqueMinimo,
                    produto.Saldo);
            }
        }

        static void CadastrarProduto(InventarioServico inventario)
        {
            Console.WriteLine("\n===== CADASTRAR PRODUTO =====");

            Console.Write("Nome: ");
            var nome = Console.ReadLine();

            Console.Write("Categoria: ");
            var categoria = Console.ReadLine();

            Console.Write("Estoque mínimo: ");
            if (!int.TryParse(Console.ReadLine(), out int estoqueMinimo) || estoqueMinimo < 0)
            {
                Console.WriteLine("Estoque mínimo deve ser um número inteiro maior ou igual a zero.");
                return;
            }

            inventario.CriarProduto(nome, categoria, estoqueMinimo);
            Console.WriteLine("Produto cadastrado com sucesso!");
        }

        static void EditarProduto(InventarioServico inventario)
        {
            Console.WriteLine("\n===== EDITAR PRODUTO =====");

            Console.Write("ID do produto a ser editado: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            var produtos = inventario.ListarProdutos();
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == default)
            {
                Console.WriteLine("Produto não encontrado.");
                return;
            }

            Console.WriteLine($"Editando produto: {produto.Nome}");

            Console.Write($"Nome [{produto.Nome}]: ");
            var nome = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nome)) nome = produto.Nome;

            Console.Write($"Categoria [{produto.Categoria}]: ");
            var categoria = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(categoria)) categoria = produto.Categoria;

            Console.Write($"Estoque mínimo [{produto.EstoqueMinimo}]: ");
            var estoqueMinimoInput = Console.ReadLine();
            int estoqueMinimo;
            if (string.IsNullOrWhiteSpace(estoqueMinimoInput))
                estoqueMinimo = produto.EstoqueMinimo;
            else if (!int.TryParse(estoqueMinimoInput, out estoqueMinimo) || estoqueMinimo < 0)
            {
                Console.WriteLine("Estoque mínimo deve ser um número inteiro maior ou igual a zero.");
                return;
            }

            inventario.AtualizarProduto(id, nome, categoria, estoqueMinimo);
            Console.WriteLine("Produto atualizado com sucesso!");
        }

        static void ExcluirProduto(InventarioServico inventario)
        {
            Console.WriteLine("\n===== EXCLUIR PRODUTO =====");

            Console.Write("ID do produto a ser excluído: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            try
            {
                inventario.RemoverProduto(id);
                Console.WriteLine("Produto excluído com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao excluir produto: {ex.Message}");
            }
        }

        static void DarEntradaEstoque(InventarioServico inventario)
        {
            Console.WriteLine("\n===== ENTRADA DE ESTOQUE =====");

            Console.Write("ID do produto: ");
            if (!int.TryParse(Console.ReadLine(), out int produtoId))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Console.Write("Quantidade: ");
            if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade <= 0)
            {
                Console.WriteLine("Quantidade deve ser maior que zero.");
                return;
            }

            Console.Write("Observação (opcional): ");
            var observacao = Console.ReadLine();

            try
            {
                inventario.EntradaEstoque(produtoId, quantidade, observacao);
                Console.WriteLine("Entrada registrada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao registrar entrada: {ex.Message}");
            }
        }

        static void DarSaidaEstoque(InventarioServico inventario)
        {
            Console.WriteLine("\n===== SAÍDA DE ESTOQUE =====");

            Console.Write("ID do produto: ");
            if (!int.TryParse(Console.ReadLine(), out int produtoId))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            Console.Write("Quantidade: ");
            if (!int.TryParse(Console.ReadLine(), out int quantidade) || quantidade <= 0)
            {
                Console.WriteLine("Quantidade deve ser maior que zero.");
                return;
            }

            Console.Write("Observação (opcional): ");
            var observacao = Console.ReadLine();

            try
            {
                inventario.SaidaEstoque(produtoId, quantidade, observacao);
                Console.WriteLine("Saída registrada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao registrar saída: {ex.Message}");
            }
        }

        static void RelatorioEstoqueMinimo(InventarioServico inventario)
        {
            Console.WriteLine("\n===== RELATÓRIO: ESTOQUE ABAIXO DO MÍNIMO =====");
            var produtos = inventario.ListarAbaixoMinimo();

            if (!produtos.Any())
            {
                Console.WriteLine("Todos os produtos estão com estoque acima do mínimo.");
                return;
            }

            Console.WriteLine("{0,-5} {1,-25} {2,-15} {3,-15} {4,-10}", "ID", "NOME", "CATEGORIA", "EST. MÍNIMO", "SALDO");
            Console.WriteLine(new string('-', 70));

            foreach (var produto in produtos)
            {
                Console.WriteLine("{0,-5} {1,-25} {2,-15} {3,-15} {4,-10}",
                    produto.Id,
                    produto.Nome,
                    produto.Categoria,
                    produto.EstoqueMinimo,
                    produto.Saldo);
            }
        }

        static void RelatorioExtratoProduto(InventarioServico inventario)
        {
            Console.WriteLine("\n===== RELATÓRIO: EXTRATO POR PRODUTO =====");

            Console.Write("ID do produto: ");
            if (!int.TryParse(Console.ReadLine(), out int produtoId))
            {
                Console.WriteLine("ID inválido.");
                return;
            }

            try
            {
                var movimentos = inventario.ExtratoPorProduto(produtoId);
                var produto = inventario.ListarProdutos().FirstOrDefault(p => p.Id == produtoId);

                Console.WriteLine($"\nEXTRATO PARA: {produto.Nome} (ID: {produto.Id})");
                Console.WriteLine("{0,-20} {1,-10} {2,-15} {3,-15}", "DATA", "TIPO", "QUANTIDADE", "SALDO");
                Console.WriteLine(new string('-', 65));

                int saldo = 0;
                foreach (var movimento in movimentos.OrderBy(m => m.Data))
                {
                    saldo += movimento.Tipo == TipoMovimento.ENTRADA ? movimento.Quantidade : -movimento.Quantidade;

                    Console.WriteLine("{0,-20} {1,-10} {2,-15} {3,-15}",
                        movimento.Data.ToString("dd/MM/yyyy HH:mm"),
                        movimento.Tipo,
                        movimento.Quantidade,
                        saldo);
                }

                Console.WriteLine($"\nSaldo atual: {saldo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gerar extrato: {ex.Message}");
            }
        }

        static void SalvarDados(InventarioServico inventario)
        {
            inventario.SaveAll();
            Console.WriteLine("Dados salvos com sucesso nos arquivos CSV!");
        }
    }
}