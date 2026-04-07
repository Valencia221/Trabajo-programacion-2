using System;

// ─── Materia global del colegio ───────────────────────────────
public class Materia
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public Profesor? ProfesorAsignado { get; set; }

    public Materia(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
        ProfesorAsignado = null;
    }

    public override string ToString()
    {
        string prof = ProfesorAsignado != null ? ProfesorAsignado.Nombre : "(sin profesor)";
        return $"[{Id}] {Nombre} — Profesor: {prof}";
    }
}

// ─── Materia inscrita por un estudiante (con nota) ────────────
public class MateriaEstudiante
{
    public Materia Materia { get; set; }
    public double Nota { get; set; }

    public MateriaEstudiante(Materia materia)
    {
        Materia = materia;
        Nota = 0.0;
    }

    public override string ToString() =>
        $"{Materia.Nombre} | Nota: {Nota:F1} | Profesor: {(Materia.ProfesorAsignado != null ? Materia.ProfesorAsignado.Nombre : "(sin profesor)")}";
}

public class ServicioMateria
{
    private static int ContadorId = 1;

    public static Materia CrearMateria()
    {
        Console.WriteLine("Ingrese nombre de la materia:");
        string nombre = Console.ReadLine() ?? "";
        while (string.IsNullOrWhiteSpace(nombre))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("El nombre no puede estar vacío. Intente de nuevo:");
            Console.ResetColor();
            nombre = Console.ReadLine() ?? "";
        }

        Materia mat = new Materia(ContadorId, nombre);
        ContadorId++;
        return mat;
    }
}
