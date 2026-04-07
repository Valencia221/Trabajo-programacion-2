using System;

public class Colegio
{
    public string Nombre { get; set; }

    private ListaEstudiantes estudiantes = new ListaEstudiantes();
    private ListaProfesores  profesores  = new ListaProfesores();
    private ListaMaterias    materias    = new ListaMaterias();

    public Colegio(string nombre)
    {
        Nombre = nombre;
    }

    // ─── Acceso a las listas (para recorrer desde Programa) ──
    public Nodo?          CabezaEstudiantes => estudiantes.Cabeza;
    public NodoProfesor?  CabezaProfesores  => profesores.Cabeza;
    public NodoMateria?   CabezaMaterias    => materias.Cabeza;

    // ═══════════════════════════════════════════════
    //  ESTUDIANTES
    // ═══════════════════════════════════════════════
    public void AgregarEstudiante(Estudiante e)       => estudiantes.Agregar(e);
    public void ListarEstudiantes()                   => estudiantes.MostrarLista();
    public Estudiante? BuscarEstudiante(int id)       => estudiantes.BuscarPorId(id);

    public bool EditarEstudiante(int id, string nombre, string apellido,
                                 string dir, long cel, string correo)
        => estudiantes.Editar(id, nombre, apellido, dir, cel, correo);

    public bool EliminarEstudiante(int id)            => estudiantes.Eliminar(id);

    // ═══════════════════════════════════════════════
    //  PROFESORES
    // ═══════════════════════════════════════════════
    public void AgregarProfesor(Profesor p)           => profesores.Agregar(p);
    public void ListarProfesores()                    => profesores.MostrarLista();
    public Profesor? BuscarProfesor(int id)           => profesores.BuscarPorId(id);
    public bool EditarProfesor(int id, string nombre) => profesores.Editar(id, nombre);

    public bool EliminarProfesor(int id)
    {
        // Quitar el profesor de cualquier materia que lo tenga asignado
        NodoMateria? nmat = materias.Cabeza;
        while (nmat != null)
        {
            if (nmat.Dato.ProfesorAsignado?.Id == id)
                nmat.Dato.ProfesorAsignado = null;
            nmat = nmat.NoSiguiente;
        }
        return profesores.Eliminar(id);
    }

    // ═══════════════════════════════════════════════
    //  MATERIAS GLOBALES
    // ═══════════════════════════════════════════════
    public void AgregarMateria(Materia m)             => materias.Agregar(m);
    public void ListarMaterias()                      => materias.MostrarLista();
    public Materia? BuscarMateria(int id)             => materias.BuscarPorId(id);
    public bool EditarMateria(int id, string nombre)  => materias.Editar(id, nombre);

    public bool AsignarProfesorAMateria(int idMateria, int idProfesor)
    {
        Materia?  mat  = materias.BuscarPorId(idMateria);
        Profesor? prof = profesores.BuscarPorId(idProfesor);
        if (mat == null || prof == null) return false;
        mat.ProfesorAsignado = prof;
        return true;
    }

    public bool EliminarMateria(int id)
    {
        // Retirar la materia de todos los estudiantes
        Nodo? nEst = estudiantes.Cabeza;
        while (nEst != null)
        {
            nEst.Dato.Materias.RetirarTodas(id);
            nEst = nEst.NoSiguiente;
        }
        return materias.Eliminar(id);
    }

    // ═══════════════════════════════════════════════
    //  MATERIAS DE UN ESTUDIANTE
    // ═══════════════════════════════════════════════
    public bool InscribirMateria(int idEstudiante, int idMateria)
    {
        Estudiante? est = estudiantes.BuscarPorId(idEstudiante);
        Materia?    mat = materias.BuscarPorId(idMateria);
        if (est == null || mat == null) return false;
        est.Materias.Inscribir(mat);
        return true;
    }

    public bool ModificarNota(int idEstudiante, int idMateria, double nota)
    {
        Estudiante? est = estudiantes.BuscarPorId(idEstudiante);
        if (est == null) return false;
        return est.Materias.ModificarNota(idMateria, nota);
    }

    public bool RetirarMateriaDeEstudiante(int idEstudiante, int idMateria)
    {
        Estudiante? est = estudiantes.BuscarPorId(idEstudiante);
        if (est == null) return false;
        return est.Materias.Retirar(idMateria);
    }

    public void ListarMateriasDeEstudiante(int idEstudiante)
    {
        Estudiante? est = estudiantes.BuscarPorId(idEstudiante);
        if (est == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Estudiante no encontrado.");
            Console.ResetColor();
            return;
        }
        est.Materias.MostrarMaterias();
    }
}
