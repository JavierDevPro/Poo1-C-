namespace POO1.Models;

public class TazaCafe : Taza
{
    public string tipoCafe { get; set; }
    public bool tieneEspuma { get; set; }
    
    //ctrl + .
    //sobre la clase TazaCafe de arriba para generar el constructor auto
    //esto se conoce como sobrecarga de constructores
    public TazaCafe(string color, string material, int capacity, int quantity, string tipoCafe, bool tieneEspuma) : base(color, material, capacity, quantity)
    {
        this.tipoCafe = tipoCafe;
        this.tieneEspuma = tieneEspuma;
    }

    
}