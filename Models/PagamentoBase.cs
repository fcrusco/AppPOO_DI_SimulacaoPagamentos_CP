using AppPOO_CP2.Interface;

namespace AppPOO_CP2.Models;

public abstract class PagamentoBase : IPagavel
{
    public decimal Valor { get; set; }
    public DateTime DataPagamento { get; set; } = DateTime.Now;

    public abstract string ProcessarPagamento();
}
