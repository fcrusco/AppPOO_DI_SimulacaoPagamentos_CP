using AppPOO_CP2.Interface;

namespace AppPOO_CP2.Services;

public class Pedido
{
    private readonly IPagavel _pagamento;

    // Injeção de Dependência via construtor
    public Pedido(IPagavel pagamento)
    {
        _pagamento = pagamento;
    }

    public void FinalizarPedido()
    {
        string resultado = _pagamento.ProcessarPagamento();
        Console.WriteLine($"\n[Log do Sistema]: {resultado}");
    }
}
