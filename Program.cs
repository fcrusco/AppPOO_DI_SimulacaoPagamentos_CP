using AppPOO_CP2.Models;
using AppPOO_CP2.Services;
using AppPOO_CP2.UI;
using System.Globalization;

bool rodando = true;

while (rodando)
{
    Menu.ExibirMenu();
    string opcao = Console.ReadLine() ?? "";

    if (opcao == "3")
    {
        Console.WriteLine("Encerrando o sistema!");
        rodando = false; 
        continue;
    }

    if (opcao != "1" && opcao != "2")
    {
        Console.WriteLine("Opção inválida! Tente novamente.");
        continue;
    }

    Console.Write("Informe o valor do pagamento: ");
    if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal valor))
    {
        Console.WriteLine("Erro: Valor inválido.");
        continue; 
    }


    if (opcao == "1")
    {
        Console.Write("Informe o número do cartão: ");
        string numCartao = Console.ReadLine() ?? "";
        var pagamento = new PagamentoCartao { Valor = valor, NumeroCartao = numCartao };
        new Pedido(pagamento).FinalizarPedido();
    }
    else
    {
        Console.Write("Informe o código de barras: ");
        string codBarras = Console.ReadLine() ?? "";
        var pagamento = new PagamentoBoleto { Valor = valor, CodigoBarras = codBarras };
        new Pedido(pagamento).FinalizarPedido();
    }
}