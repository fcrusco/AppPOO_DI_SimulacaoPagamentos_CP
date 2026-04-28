namespace AppPOO_CP2.Interface;

public interface IPagavel
{
    decimal Valor { get; set; }
    string ProcessarPagamento();
}
