// Operação de VENDA — Partial Class (parte 2: método polimórfico)
public partial class SellOperation
{
    public override string GetDetails()
    {
        return $"VENDA:  [{Id:D3}] {DataHora:dd/MM/yyyy HH:mm} - {CodAtivo} x{Quantidade} @ R$ {Preco:N2} = R$ {GetTotal():N2}";
    }
}
