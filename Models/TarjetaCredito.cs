namespace POO1.Models;

public class TarjetaCredito : Tarjeta
{
    public string franquicia { get; set; }

    public TarjetaCredito(string numero, double saldo, string franquicia) : base(numero, saldo)
    {
        this.franquicia = franquicia;
    }
}