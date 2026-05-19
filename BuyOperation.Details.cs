// Operação de COMPRA — Partial Class (parte 2: método polimórfico)
public partial class BuyOperation
{
    public override string GetDetails()
    {
        return $"COMPRA: [{Id:D3}] {DataHora:dd/MM/yyyy HH:mm} - {CodAtivo} x{Quantidade} @ R$ {Preco:N2} = R$ {GetTotal():N2}";
    }
}
