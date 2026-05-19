// Classe abstrata base para operações financeiras
// Usa campo static para gerar IDs únicos e sequenciais
public abstract class Operation : IOperation
{
    // Contador estático compartilhado por todas as instâncias
    private static int _nextId = 1;

    public int Id { get; private set; }
    public DateTime DataHora { get; private set; }
    public string CodAtivo { get; set; }
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }

    protected Operation(string codAtivo, int quantidade, decimal preco)
    {
        Id = _nextId++;
        DataHora = DateTime.Now;
        CodAtivo = codAtivo;
        Quantidade = quantidade;
        Preco = preco;
    }

    // Calcula o valor total da operação
    public decimal GetTotal() => Quantidade * Preco;

    // Método abstrato — cada subclasse implementa do seu jeito (polimorfismo)
    public abstract string GetDetails();
}
