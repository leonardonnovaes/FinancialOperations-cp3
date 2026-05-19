// Operação de COMPRA — Partial Class (parte 1: construtor)
public partial class BuyOperation : Operation
{
    public BuyOperation(string codAtivo, int quantidade, decimal preco)
        : base(codAtivo, quantidade, preco)
    {
    }
}
