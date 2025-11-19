namespace EstoqueConsole.Modelo
{
    public enum TipoMovimento
    {
        ENTRADA,
        SAIDA
    }

    public record struct Movimento(
        int Id,
        int ProdutoId,
        TipoMovimento Tipo,
        int Quantidade,
        DateTime Data,
        string Observacao
    );
}