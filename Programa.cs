using System;
 
public class Programa
{
    // El colegio arranca en null hasta que el usuario lo cree
    static Colegio? colegio = null;
 
    public static void Main()
    {
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║   SISTEMA DE GESTIÓN DE COLEGIO      ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
 
        bool continuar = true;
        while (continuar)
        {
            string encabezado = colegio == null ? "SIN COLEGIO CREADO" : colegio.Nombre.ToUpper();
            Console.WriteLine($"\n========= {encabezado} =========");
            Console.WriteLine("1. Crear / Renombrar colegio");
            Console.WriteLine("2. Gestionar Estudiantes");
            Console.WriteLine("3. Gestionar Profesores");
            Console.WriteLine("4. Gestionar Materias del colegio");
            Console.WriteLine("5. Materias de un Estudiante");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");
 
            switch (Console.ReadLine() ?? "")
            {
                case "1": CrearORenombrarColegio(); break;
                case "2": if (VerificarColegio()) MenuEstudiantes(); break;
                case "3": if (VerificarColegio()) MenuProfesores();  break;
                case "4": if (VerificarColegio()) MenuMaterias();    break;
                case "5": if (VerificarColegio()) MenuMateriasEstudiante(); break;
                case "6":
                    continuar = false;
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default: Error("OPCIÓN INVÁLIDA"); break;
            }
        }
    }
 
    // ─── Crea el colegio si no existe, o lo renombra si ya existe ───
    static void CrearORenombrarColegio()
    {
        string nombre = LeerTextoNoVacio("Nombre del colegio: ");
        if (colegio == null)
        {
            colegio = new Colegio(nombre);
            Exito("Colegio '" + colegio.Nombre + "' creado.");
        }
        else
        {
            colegio.Nombre = nombre;
            Exito("Colegio renombrado a '" + colegio.Nombre + "'.");
        }
    }
 
    // ─── Verifica que el colegio exista antes de operar ─────────────
    static bool VerificarColegio()
    {
        if (colegio == null)
        {
            Aviso("Primero cree un colegio en el menú principal.");
            return false;
        }
        return true;
    }
 
    static void MenuEstudiantes()
    {
        bool activo = true;
        while (activo)
        {
            Console.WriteLine("\n--- ESTUDIANTES ---");
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Listar estudiantes");
            Console.WriteLine("3. Buscar estudiante por ID");
            Console.WriteLine("4. Editar estudiante");
            Console.WriteLine("5. Eliminar estudiante");
            Console.WriteLine("6. Volver");
            Console.Write("Opción: ");
 
            switch (Console.ReadLine() ?? "")
            {
                case "1":
                    Estudiante nuevo = ServicioEstudiante.CrearEstudiante();
                    colegio.AgregarEstudiante(nuevo);
                    Exito($"Estudiante '{nuevo.Nombre}' guardado con ID {nuevo.Id}.");
                    break;
                case "2":
                    colegio.ListarEstudiantes();
                    break;
                case "3":
                    Console.WriteLine("Ingrese ID a buscar:");
                    int idBuscar = LeerEntero();
                    Estudiante? encontrado = colegio.BuscarEstudiante(idBuscar);
                    if (encontrado == null) { Error("Estudiante no encontrado."); }
                    else Console.WriteLine(encontrado.ToString());
                    break;
                case "4":
                    Console.WriteLine("Ingrese ID del estudiante a editar:");
                    int idEditar = LeerEntero();
                    Estudiante? estEditar = colegio.BuscarEstudiante(idEditar);
                    if (estEditar == null) { Error("Estudiante no encontrado."); break; }
                    Console.WriteLine($"Editando: {estEditar}");
                    Console.WriteLine("Nuevo nombre (Enter para mantener):"); string nNombre = Console.ReadLine() ?? "";
                    Console.WriteLine("Nuevo apellido (Enter para mantener):"); string nApellido = Console.ReadLine() ?? "";
                    Console.WriteLine("Nueva dirección (Enter para mantener):"); string nDir = Console.ReadLine() ?? "";
                    Console.WriteLine("Nuevo celular (0 para mantener):"); long nCel; long.TryParse(Console.ReadLine(), out nCel);
                    Console.WriteLine("Nuevo correo (Enter para mantener):"); string nCorreo = Console.ReadLine() ?? "";
                    colegio.EditarEstudiante(idEditar, nNombre, nApellido, nDir, nCel, nCorreo);
                    Exito("Estudiante actualizado.");
                    break;
                case "5":
                    Console.WriteLine("Ingrese ID del estudiante a eliminar:");
                    int idElim = LeerEntero();
                    if (colegio.EliminarEstudiante(idElim)) { Exito("Estudiante eliminado."); }
                    else { Error("Estudiante no encontrado."); }
                    break;
                case "6": activo = false; break;
                default: Error("OPCIÓN INVÁLIDA"); break;
            }
        }
    }
 
    static void MenuProfesores()
    {
        bool activo = true;
        while (activo)
        {
            Console.WriteLine("\n--- PROFESORES ---");
            Console.WriteLine("1. Agregar profesor");
            Console.WriteLine("2. Listar profesores");
            Console.WriteLine("3. Buscar profesor por ID");
            Console.WriteLine("4. Editar profesor");
            Console.WriteLine("5. Eliminar profesor");
            Console.WriteLine("6. Volver");
            Console.Write("Opción: ");
 
            switch (Console.ReadLine() ?? "")
            {
                case "1":
                    Profesor nuevoP = ServicioProfesor.CrearProfesor();
                    colegio.AgregarProfesor(nuevoP);
                    Exito($"Profesor '{nuevoP.Nombre}' guardado con ID {nuevoP.Id}.");
                    break;
                case "2": colegio.ListarProfesores(); break;
                case "3":
                    Console.WriteLine("Ingrese ID a buscar:");
                    int idBP = LeerEntero();
                    Profesor? profEncontrado = colegio.BuscarProfesor(idBP);
                    if (profEncontrado == null) { Error("Profesor no encontrado."); }
                    else Console.WriteLine(profEncontrado.ToString());
                    break;
                case "4":
                    Console.WriteLine("Ingrese ID del profesor a editar:");
                    int idEP = LeerEntero();
                    Console.WriteLine("Nuevo nombre:"); string nNomProf = Console.ReadLine() ?? "";
                    if (colegio.EditarProfesor(idEP, nNomProf)) { Exito("Profesor actualizado."); }
                    else { Error("Profesor no encontrado."); }
                    break;
                case "5":
                    Console.WriteLine("Ingrese ID del profesor a eliminar:");
                    int idDelP = LeerEntero();
                    if (colegio.EliminarProfesor(idDelP)) { Exito("Profesor eliminado."); }
                    else { Error("Profesor no encontrado."); }
                    break;
                case "6": activo = false; break;
                default: Error("OPCIÓN INVÁLIDA"); break;
            }
        }
    }
 
    static void MenuMaterias()
    {
        bool activo = true;
        while (activo)
        {
            Console.WriteLine("\n--- MATERIAS DEL COLEGIO ---");
            Console.WriteLine("1. Agregar materia");
            Console.WriteLine("2. Listar materias");
            Console.WriteLine("3. Asignar profesor a materia");
            Console.WriteLine("4. Editar nombre de materia");
            Console.WriteLine("5. Eliminar materia");
            Console.WriteLine("6. Volver");
            Console.Write("Opción: ");
 
            switch (Console.ReadLine() ?? "")
            {
                case "1":
                    Materia nuevaM = ServicioMateria.CrearMateria();
                    colegio.AgregarMateria(nuevaM);
                    Exito($"Materia '{nuevaM.Nombre}' creada con ID {nuevaM.Id}.");
                    break;
                case "2": colegio.ListarMaterias(); break;
                case "3":
                    colegio.ListarMaterias();
                    Console.WriteLine("Ingrese ID de la materia:"); int idMatAsig = LeerEntero();
                    colegio.ListarProfesores();
                    Console.WriteLine("Ingrese ID del profesor:"); int idProfAsig = LeerEntero();
                    if (colegio.AsignarProfesorAMateria(idMatAsig, idProfAsig)) { Exito("Profesor asignado."); }
                    else { Error("Materia o profesor no encontrado."); }
                    break;
                case "4":
                    Console.WriteLine("Ingrese ID de la materia a editar:"); int idEditM = LeerEntero();
                    Console.WriteLine("Nuevo nombre:"); string nNomMat = Console.ReadLine() ?? "";
                    if (colegio.EditarMateria(idEditM, nNomMat)) { Exito("Materia actualizada."); }
                    else { Error("Materia no encontrada."); }
                    break;
                case "5":
                    Console.WriteLine("Ingrese ID de la materia a eliminar:"); int idDelM = LeerEntero();
                    if (colegio.EliminarMateria(idDelM)) { Exito("Materia eliminada."); }
                    else { Error("Materia no encontrada."); }
                    break;
                case "6": activo = false; break;
                default: Error("OPCIÓN INVÁLIDA"); break;
            }
        }
    }
 
    static void MenuMateriasEstudiante()
    {
        Console.WriteLine("\nIngrese ID del estudiante:");
        int idEst = LeerEntero();
        Estudiante? est = colegio.BuscarEstudiante(idEst);
        if (est == null) { Error("Estudiante no encontrado."); return; }
 
        Console.WriteLine($"\nEstudiante: {est.Nombre} {est.Apellido}");
        bool activo = true;
        while (activo)
        {
            Console.WriteLine("\n--- MATERIAS DEL ESTUDIANTE ---");
            Console.WriteLine("1. Inscribir materia");
            Console.WriteLine("2. Ver materias");
            Console.WriteLine("3. Modificar nota");
            Console.WriteLine("4. Retirar materia");
            Console.WriteLine("5. Volver");
            Console.Write("Opción: ");
 
            switch (Console.ReadLine() ?? "")
            {
                case "1":
                    colegio.ListarMaterias();
                    Console.WriteLine("Ingrese ID de la materia:"); int idInsc = LeerEntero();
                    colegio.InscribirMateria(idEst, idInsc);
                    break;
                case "2": colegio.ListarMateriasDeEstudiante(idEst); break;
                case "3":
                    colegio.ListarMateriasDeEstudiante(idEst);
                    Console.WriteLine("Ingrese ID de la materia:"); int idMod = LeerEntero();
                    Console.WriteLine("Nueva nota (0.0 - 5.0):"); double nota;
                    while (!double.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 5)
                    { Error("Nota inválida:"); }
                    if (colegio.ModificarNota(idEst, idMod, nota)) { Exito("Nota actualizada."); }
                    else { Error("Materia no encontrada."); }
                    break;
                case "4":
                    colegio.ListarMateriasDeEstudiante(idEst);
                    Console.WriteLine("Ingrese ID de la materia:"); int idRet = LeerEntero();
                    if (colegio.RetirarMateriaDeEstudiante(idEst, idRet)) { Exito("Materia retirada."); }
                    else { Error("Materia no encontrada."); }
                    break;
                case "5": activo = false; break;
                default: Error("OPCIÓN INVÁLIDA"); break;
            }
        }
    }
 
    // ─── Helpers de utilidad ────────────────────────────────────────
    static int LeerEntero()
    {
        int valor;
        while (!int.TryParse(Console.ReadLine(), out valor))
        { Error("Valor inválido. Ingrese un número:"); }
        return valor;
    }
 
    static string LeerTextoNoVacio(string mensaje)
    {
        Console.Write(mensaje);
        string texto = Console.ReadLine() ?? "";
        while (string.IsNullOrWhiteSpace(texto))
        {
            Aviso("El campo no puede estar vacío.");
            Console.Write(mensaje);
            texto = Console.ReadLine() ?? "";
        }
        return texto;
    }
 
    static void Exito(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(mensaje);
        Console.ResetColor();
    }
 
    static void Aviso(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(mensaje);
        Console.ResetColor();
    }
 
    static void Error(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(mensaje);
        Console.ResetColor();
    }
}