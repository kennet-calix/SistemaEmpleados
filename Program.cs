class Program
{
    static void Main(string[] args)
    {
        Gerente gerente = new Gerente
        {
            ID = 1,
            Nombre = "Carlos Martínez",
            SalarioBase = 35000,
            BonoAnual = 50000
        };

        Desarrollador desarrollador = new Desarrollador
        {
            ID = 2,
            Nombre = "Ana López",
            SalarioBase = 28000,
            LenguajePrincipal = "C#"
        };

        Contador contador = new Contador
        {
            ID = 3,
            Nombre = "Luis Hernández",
            SalarioBase = 25000,
            HorasExtras = 20,
            PagoPorHoraExtra = 300
        };

        gerente.MostrarInformacion();
        desarrollador.MostrarInformacion();
        contador.MostrarInformacion();

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}