using System;

// Nodo para lista de Estudiantes
public class Nodo
{
    public Estudiante Dato;
    public Nodo? NoSiguiente;

    public Nodo(Estudiante dato)
    {
        Dato = dato;
        NoSiguiente = null;
    }
}

// Nodo para lista de Profesores
public class NodoProfesor
{
    public Profesor Dato;
    public NodoProfesor? NoSiguiente;

    public NodoProfesor(Profesor dato)
    {
        Dato = dato;
        NoSiguiente = null;
    }
}

// Nodo para lista global de Materias
public class NodoMateria
{
    public Materia Dato;
    public NodoMateria? NoSiguiente;

    public NodoMateria(Materia dato)
    {
        Dato = dato;
        NoSiguiente = null;
    }
}

// Nodo para la lista de materias inscritas de un Estudiante
public class NodoMateriaEstudiante
{
    public MateriaEstudiante Dato;
    public NodoMateriaEstudiante? NoSiguiente;

    public NodoMateriaEstudiante(MateriaEstudiante dato)
    {
        Dato = dato;
        NoSiguiente = null;
    }
}
