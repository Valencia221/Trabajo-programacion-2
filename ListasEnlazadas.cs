using System;

// ─── Lista enlazada de Estudiantes ───────────────────────────
public class ListaEstudiantes
{
    public Nodo? Cabeza;

    public void Agregar(Estudiante alumno)
    {
        Nodo nuevoNodo = new Nodo(alumno);
        if (Cabeza == null)
        {
            Cabeza = nuevoNodo;
        }
        else
        {
            Nodo actual = Cabeza;
            while (actual.NoSiguiente != null)
                actual = actual.NoSiguiente;
            actual.NoSiguiente = nuevoNodo;
        }
    }

    public void MostrarLista()
    {
        Nodo? actual = Cabeza;
        if (actual == null)
        {
            Console.WriteLine("No hay estudiantes registrados.");
            return;
        }
        while (actual != null)
        {
            Console.WriteLine(actual.Dato.ToString());
            actual = actual.NoSiguiente;
        }
        Console.WriteLine("-------------------------------------");
    }

    public Estudiante? BuscarPorId(int id)
    {
        Nodo? actual = Cabeza;
        while (actual != null)
        {
            if (actual.Dato.Id == id) return actual.Dato;
            actual = actual.NoSiguiente;
        }
        return null;
    }

    public bool Eliminar(int id)
    {
        if (Cabeza == null) return false;
        if (Cabeza.Dato.Id == id)
        {
            Cabeza = Cabeza.NoSiguiente;
            return true;
        }
        Nodo actual = Cabeza;
        while (actual.NoSiguiente != null)
        {
            if (actual.NoSiguiente.Dato.Id == id)
            {
                actual.NoSiguiente = actual.NoSiguiente.NoSiguiente;
                return true;
            }
            actual = actual.NoSiguiente;
        }
        return false;
    }

    public bool Editar(int id, string nuevoNombre, string nuevoApellido, string nuevaDireccion, long nuevoCelular, string nuevoCorreo)
    {
        Estudiante? est = BuscarPorId(id);
        if (est == null) return false;
        if (!string.IsNullOrWhiteSpace(nuevoNombre))   est.Nombre    = nuevoNombre;
        if (!string.IsNullOrWhiteSpace(nuevoApellido)) est.Apellido  = nuevoApellido;
        if (!string.IsNullOrWhiteSpace(nuevaDireccion))est.Direccion = nuevaDireccion;
        if (nuevoCelular > 0)                          est.Celular   = nuevoCelular;
        if (!string.IsNullOrWhiteSpace(nuevoCorreo))   est.Correo    = nuevoCorreo;
        return true;
    }
}


// ─── Lista enlazada de Profesores ────────────────────────────
public class ListaProfesores
{
    public NodoProfesor? Cabeza;

    public void Agregar(Profesor profesor)
    {
        NodoProfesor nuevoNodo = new NodoProfesor(profesor);
        if (Cabeza == null)
        {
            Cabeza = nuevoNodo;
        }
        else
        {
            NodoProfesor actual = Cabeza;
            while (actual.NoSiguiente != null)
                actual = actual.NoSiguiente;
            actual.NoSiguiente = nuevoNodo;
        }
    }

    public void MostrarLista()
    {
        NodoProfesor? actual = Cabeza;
        if (actual == null)
        {
            Console.WriteLine("No hay profesores registrados.");
            return;
        }
        while (actual != null)
        {
            Console.WriteLine(actual.Dato.ToString());
            actual = actual.NoSiguiente;
        }
        Console.WriteLine("-------------------------------------");
    }

    public Profesor? BuscarPorId(int id)
    {
        NodoProfesor? actual = Cabeza;
        while (actual != null)
        {
            if (actual.Dato.Id == id) return actual.Dato;
            actual = actual.NoSiguiente;
        }
        return null;
    }

    public bool Eliminar(int id)
    {
        if (Cabeza == null) return false;
        if (Cabeza.Dato.Id == id)
        {
            Cabeza = Cabeza.NoSiguiente;
            return true;
        }
        NodoProfesor actual = Cabeza;
        while (actual.NoSiguiente != null)
        {
            if (actual.NoSiguiente.Dato.Id == id)
            {
                actual.NoSiguiente = actual.NoSiguiente.NoSiguiente;
                return true;
            }
            actual = actual.NoSiguiente;
        }
        return false;
    }

    public bool Editar(int id, string nuevoNombre)
    {
        Profesor? prof = BuscarPorId(id);
        if (prof == null) return false;
        if (!string.IsNullOrWhiteSpace(nuevoNombre)) prof.Nombre = nuevoNombre;
        return true;
    }
}


// ─── Lista enlazada global de Materias del colegio ───────────
public class ListaMaterias
{
    public NodoMateria? Cabeza;

    public void Agregar(Materia materia)
    {
        NodoMateria nuevoNodo = new NodoMateria(materia);
        if (Cabeza == null)
        {
            Cabeza = nuevoNodo;
        }
        else
        {
            NodoMateria actual = Cabeza;
            while (actual.NoSiguiente != null)
                actual = actual.NoSiguiente;
            actual.NoSiguiente = nuevoNodo;
        }
    }

    public void MostrarLista()
    {
        NodoMateria? actual = Cabeza;
        if (actual == null)
        {
            Console.WriteLine("No hay materias registradas.");
            return;
        }
        while (actual != null)
        {
            Console.WriteLine(actual.Dato.ToString());
            actual = actual.NoSiguiente;
        }
        Console.WriteLine("-------------------------------------");
    }

    public Materia? BuscarPorId(int id)
    {
        NodoMateria? actual = Cabeza;
        while (actual != null)
        {
            if (actual.Dato.Id == id) return actual.Dato;
            actual = actual.NoSiguiente;
        }
        return null;
    }

    public bool Eliminar(int id)
    {
        if (Cabeza == null) return false;
        if (Cabeza.Dato.Id == id)
        {
            Cabeza = Cabeza.NoSiguiente;
            return true;
        }
        NodoMateria actual = Cabeza;
        while (actual.NoSiguiente != null)
        {
            if (actual.NoSiguiente.Dato.Id == id)
            {
                actual.NoSiguiente = actual.NoSiguiente.NoSiguiente;
                return true;
            }
            actual = actual.NoSiguiente;
        }
        return false;
    }

    public bool Editar(int id, string nuevoNombre)
    {
        Materia? mat = BuscarPorId(id);
        if (mat == null) return false;
        if (!string.IsNullOrWhiteSpace(nuevoNombre)) mat.Nombre = nuevoNombre;
        return true;
    }
}


// ─── Lista enlazada de materias de un Estudiante (con nota) ──
public class ListaMateriasEstudiante
{
    public NodoMateriaEstudiante? Cabeza;

    public void Inscribir(Materia materia)
    {
        // Verificar que no esté ya inscrita
        if (BuscarPorId(materia.Id) != null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("¡La materia ya está inscrita para este estudiante!");
            Console.ResetColor();
            return;
        }

        NodoMateriaEstudiante nuevoNodo = new NodoMateriaEstudiante(new MateriaEstudiante(materia));
        if (Cabeza == null)
        {
            Cabeza = nuevoNodo;
        }
        else
        {
            NodoMateriaEstudiante actual = Cabeza;
            while (actual.NoSiguiente != null)
                actual = actual.NoSiguiente;
            actual.NoSiguiente = nuevoNodo;
        }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Materia '{materia.Nombre}' inscrita exitosamente.");
        Console.ResetColor();
    }

    public void MostrarMaterias()
    {
        NodoMateriaEstudiante? actual = Cabeza;
        if (actual == null)
        {
            Console.WriteLine("Este estudiante no tiene materias inscritas.");
            return;
        }
        while (actual != null)
        {
            Console.WriteLine($"  • {actual.Dato.ToString()}");
            actual = actual.NoSiguiente;
        }
        Console.WriteLine("-------------------------------------");
    }

    public MateriaEstudiante? BuscarPorId(int idMateria)
    {
        NodoMateriaEstudiante? actual = Cabeza;
        while (actual != null)
        {
            if (actual.Dato.Materia.Id == idMateria) return actual.Dato;
            actual = actual.NoSiguiente;
        }
        return null;
    }

    public bool ModificarNota(int idMateria, double nuevaNota)
    {
        MateriaEstudiante? me = BuscarPorId(idMateria);
        if (me == null) return false;
        me.Nota = nuevaNota;
        return true;
    }

    public bool Retirar(int idMateria)
    {
        if (Cabeza == null) return false;
        if (Cabeza.Dato.Materia.Id == idMateria)
        {
            Cabeza = Cabeza.NoSiguiente;
            return true;
        }
        NodoMateriaEstudiante actual = Cabeza;
        while (actual.NoSiguiente != null)
        {
            if (actual.NoSiguiente.Dato.Materia.Id == idMateria)
            {
                actual.NoSiguiente = actual.NoSiguiente.NoSiguiente;
                return true;
            }
            actual = actual.NoSiguiente;
        }
        return false;
    }

    // Retira todas las materias con ese id (usado al eliminar materia global)
    public void RetirarTodas(int idMateria)
    {
        Retirar(idMateria);
    }
}
