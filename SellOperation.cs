// Operação de VENDA — Partial Class (parte 1: construtor)
public partial class SellOperation : Operation
{
    public SellOperation(string codAtivo, int quantidade, decimal preco)
        : base(codAtivo, quantidade, preco)
    {
    }
}
