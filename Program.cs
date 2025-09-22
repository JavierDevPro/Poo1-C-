namespace POO1;
using POO1.Models;

public class Program
{
    public static void Main(string[] args)
    {
        Taza taza = new Taza("negro", "ceramica", 300, 20);
        taza.llenar(300);
        taza.beber(100);
        if (taza.preguntarVaciar())
        {
            taza.vaciar();
        }

        TazaCafe cafesito = new TazaCafe("toile", "desechable", 90, 10, "Moca", true);
    }
}