# Sistema de Operações Financeiras

Console Application em C# / .NET 8 para registro de compras e vendas de ativos financeiros.

## Integrantes

| Nome | RM |
|------|----|
| Nome 1 | RM000001 |
| Nome 2 | RM000002 |
| Nome 3 | RM000003 |
| Nome 4 | RM000004 |
| Nome 5 | RM000005 |

## Como executar

```bash
dotnet run
```

## Estrutura dos arquivos

```
FinancialOperations/
├── IOperation.cs            # Interface
├── Operation.cs             # Classe abstrata com ID static
├── BuyOperation.cs          # Partial class - COMPRA (construtor)
├── BuyOperation.Details.cs  # Partial class - COMPRA (GetDetails)
├── SellOperation.cs         # Partial class - VENDA (construtor)
├── SellOperation.Details.cs # Partial class - VENDA (GetDetails)
├── Program.cs               # Menu principal + lógica
└── FinancialOperations.csproj
```

## Evidências de teste

### Menu
```
=== MENU ===
1 - Registrar operação
2 - Listar operações
3 - Mostrar valor total
0 - Sair
Escolha:
```

### Registrar compra
```
--- Registrar Operação ---
1 - Compra  |  2 - Venda
Tipo: 1
Código do ativo (ex: PETR4): PETR4
Quantidade: 10
Preço unitário (R$): 2,00
Operação registrada com sucesso!
```

### Listar operações
```
--- Histórico de Operações ---
COMPRA: [001] 11/05/2025 19:08 - PETR4 x10 @ R$ 2,00 = R$ 20,00
COMPRA: [002] 11/05/2025 19:08 - VALE3 x20 @ R$ 3,00 = R$ 60,00
VENDA:  [003] 11/05/2025 19:08 - ITUB4 x10 @ R$ 2,00 = R$ 20,00
```

### Totais
```
--- Totais ---
Valor total de compras:  R$ 80,00
Valor total de vendas:   R$ 20,00
```

### Tratamento de erro
```
Quantidade: -5
Erro: Quantidade inválida. Informe um número inteiro positivo.
```
