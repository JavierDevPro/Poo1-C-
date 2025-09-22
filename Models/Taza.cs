namespace POO1.Models;

public class Taza
{
    public string color { get; set;}
    public string size { get; set;}
    public string material { get; set;}
    public int capacity { get; set;}
    public int quantity { get; set; }
    public int actualQuantity { get; set; }

    //Constructor
    public Taza(string color, string material, int capacity, int quantity)
    {
        this.color = color;
        this.material = material;
        this.capacity = capacity;
        this.quantity = quantity;
        actualQuantity = 0;
    }
    
    //Metodo llenar
    public void llenar(int quantity)
    {
        if (actualQuantity + quantity > capacity)
        {
            actualQuantity = quantity;
            Console.WriteLine("La taza esta llena");
        }
        else
        {
            actualQuantity += quantity;
            Console.WriteLine($"Se agrego {actualQuantity} a la taza");
        }
    }

    public void beber(int quantity)
    {
        if (actualQuantity < quantity)
        {
            Console.WriteLine("No hay suficiente liquido");
        }
        else
        {
            actualQuantity -= quantity;
            Console.WriteLine($"Bebiste: {quantity} y dejaste: {actualQuantity} en tu taza.\nDe color {color} de una capacidad total de ({capacity})ml.");
        }
    }

    public void vaciar()
    {
        if (actualQuantity > 0)
        {
            actualQuantity -= actualQuantity;
            Console.WriteLine($"Tu taza de colo {color} quedo vacia correctamente y quedo en {actualQuantity}ml.");
        }
        else
        {
            Console.WriteLine($"Tu taza ya estaba vacia, tonoto! {actualQuantity}");
        }
    }

    public bool preguntarVaciar()
    {
        Console.WriteLine("No te gusto la bebida, deseas vaciar tu taza? \n(SI/S) - para vaciar");
        string resp = Console.ReadLine().ToUpper();
        if (resp == "SI" || resp == "S")
        {
            return true;
        }
        else
        {
            Console.WriteLine("Mucho gusto!");
            return false;
        }
    }

    //Esto es lo que permite polimorfizmo
    //Si en una clase se encuentra un virtual ya se sabe que es el padre
    //esto permite modificar el metodo atravez de 
    //OverWrite
    public virtual void mostrarInfo()
    {
        Console.WriteLine($"El color de la taza es: {color}\ny el material es: {material}.");
    }
}