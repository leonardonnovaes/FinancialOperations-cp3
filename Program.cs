// ============================================================
//  SISTEMA DE OPERAÇÕES FINANCEIRAS
//  Banco de dados em memória usando List<Operation>
// ============================================================

List<Operation> operacoes = new List<Operation>();

string opcao;

do
{
    Console.WriteLine();
    Console.WriteLine("=== MENU ===");
    Console.WriteLine("1 - Registrar operação");
    Console.WriteLine("2 - Listar operações");
    Console.WriteLine("3 - Mostrar valor total");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");
    opcao = Console.ReadLine() ?? "";

    switch (opcao)
    {
        case "1":
            RegistrarOperacao();
            break;
        case "2":
            ListarOperacoes();
            break;
        case "3":
            MostrarTotais();
            break;
        case "0":
            Console.WriteLine("Encerrando. Até logo!");
            break;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

} while (opcao != "0");


// ── Registrar operação ────────────────────────────────────────
void RegistrarOperacao()
{
    try
    {
        Console.WriteLine("\n--- Registrar Operação ---");
        Console.WriteLine("1 - Compra  |  2 - Venda");
        Console.Write("Tipo: ");
        string tipo = Console.ReadLine() ?? "";

        if (tipo != "1" && tipo != "2")
            throw new Exception("Tipo inválido. Digite 1 ou 2.");

        Console.Write("Código do ativo (ex: PETR4): ");
        string cod = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(cod))
            throw new Exception("Código do ativo não pode ser vazio.");

        Console.Write("Quantidade: ");
        if (!int.TryParse(Console.ReadLine(), out int qtd) || qtd <= 0)
            throw new Exception("Quantidade inválida. Informe um número inteiro positivo.");

        Console.Write("Preço unitário (R$): ");
        string precoStr = (Console.ReadLine() ?? "").Replace(",", ".");
        if (!decimal.TryParse(precoStr, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal preco) || preco <= 0)
            throw new Exception("Preço inválido.");

        // Herança + polimorfismo: cria o tipo certo conforme escolha
        if (tipo == "1")
            operacoes.Add(new BuyOperation(cod, qtd, preco));
        else
            operacoes.Add(new SellOperation(cod, qtd, preco));

        Console.WriteLine("Operação registrada com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }
}


// ── Listar operações ──────────────────────────────────────────
void ListarOperacoes()
{
    Console.WriteLine("\n--- Histórico de Operações ---");

    if (operacoes.Count == 0)
    {
        Console.WriteLine("Nenhuma operação registrada.");
        return;
    }

    // Polimorfismo: GetDetails() chama a versão correta (BuyOperation ou SellOperation)
    for (int i = 0; i < operacoes.Count; i++)
    {
        Console.WriteLine(operacoes[i].GetDetails());
    }
}


// ── Mostrar totais ────────────────────────────────────────────
void MostrarTotais()
{
    Console.WriteLine("\n--- Totais ---");

    decimal totalCompras = 0;
    decimal totalVendas = 0;

    foreach (Operation op in operacoes)
    {
        if (op is BuyOperation)
            totalCompras += op.GetTotal();
        else if (op is SellOperation)
            totalVendas += op.GetTotal();
    }

    Console.WriteLine($"Valor total de compras:  R$ {totalCompras:N2}");
    Console.WriteLine($"Valor total de vendas:   R$ {totalVendas:N2}");
}
