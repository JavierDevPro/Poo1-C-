namespace POO1.Models;

public class Tarjeta
{
    public string numero { get; set; }
    public double saldo { get; set; }

    public Tarjeta(string numero, double saldo)
    {
        this.numero = numero;
        this.saldo = saldo;
    }
}