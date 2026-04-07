using System;

// ─── Profesor ────────────────────────────────────────────────
public class Profesor
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public Profesor(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public override string ToString() => $"[{Id}] {Nombre}";
}

public class ServicioProfesor
{
    private static int ContadorId = 1;

    public static Profesor CrearProfesor()
    {
        Console.WriteLine("Ingrese nombre del profesor:");
        string nombre = Console.ReadLine() ?? "";
        while (string.IsNullOrWhiteSpace(nombre))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El nombre no puede estar vacío. Intente de nuevo:");
            Console.ResetColor();
            nombre = Console.ReadLine() ?? "";
        }

        Profesor prof = new Profesor(ContadorId, nombre);
        ContadorId++;
        return prof;
    }
}
