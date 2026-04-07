using System;

// ─── Estudiante ───────────────────────────────────────────────
public class Estudiante
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Direccion { get; set; }
    public long Celular { get; set; }
    public string Correo { get; set; }
    public ListaMateriasEstudiante Materias { get; set; }

    public Estudiante(int id, string nombre, string apellido, string direccion, long celular, string correo)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Direccion = direccion;
        Celular = celular;
        Correo = correo;
        Materias = new ListaMateriasEstudiante();
    }

    public override string ToString() =>
        $"[{Id}] {Nombre} {Apellido} | Dir: {Direccion} | Cel: {Celular} | Correo: {Correo}";
}

public class ServicioEstudiante
{
    private static int ContadorId = 1;

    public static Estudiante CrearEstudiante()
    {
        Console.WriteLine("Ingrese nombre del estudiante:");
        string nombre = Console.ReadLine() ?? "";
        while (string.IsNullOrWhiteSpace(nombre))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El nombre no puede estar vacío. Intente de nuevo:");
            Console.ResetColor();
            nombre = Console.ReadLine() ?? "";
        }

        Console.WriteLine("Ingrese apellido del estudiante:");
        string apellido = Console.ReadLine() ?? "";
        while (string.IsNullOrWhiteSpace(apellido))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El apellido no puede estar vacío. Intente de nuevo:");
            Console.ResetColor();
            apellido = Console.ReadLine() ?? "";
        }

        Console.WriteLine("Ingrese dirección del estudiante:");
        string direccion = Console.ReadLine() ?? "";

        Console.WriteLine("Ingrese celular del estudiante:");
        long celular;
        while (!long.TryParse(Console.ReadLine(), out celular))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Celular inválido. Intente de nuevo:");
            Console.ResetColor();
        }

        Console.WriteLine("Ingrese correo del estudiante:");
        string correo = Console.ReadLine() ?? "";

        Estudiante est = new Estudiante(ContadorId, nombre, apellido, direccion, celular, correo);
        ContadorId++;
        return est;
    }
}
