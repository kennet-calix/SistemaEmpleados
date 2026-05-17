
public class Desarrollador : Empleado
{
    public string LenguajePrincipal { get; set; } = "";

    public override double CalcularSalarioAnual()
    {
        return SalarioBase * 12;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("===== Información del Desarrollador =====");
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Salario Base: {SalarioBase}");
        Console.WriteLine($"Lenguaje Principal: {LenguajePrincipal}");
        Console.WriteLine($"Salario Anual: {CalcularSalarioAnual()}");
        Console.WriteLine();
    }
}