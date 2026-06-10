using Misistema.Modelos;


static void Main(string[] args)
{
    List<Medico> medicos = new List<Medico>
    {
        
    };
    List<Enfermero> listaEnfermeros = new List<Enfermero>
    {
        
    };
    List<Paciente> pacientes = new List<Paciente>
    {
        
    };
    List<Turno> turnos = new List<Turno>
    {
       
    };
}
// Asumo que tu lista está declarada algo así:
// List<Enfermero> listaEnfermeros = new List<Enfermero>();

Console.WriteLine("=== Registro de Nuevo Enfermero ===");

// 1. Solicitar y capturar el Nombre
Console.Write("Ingrese el nombre: ");
string nombre = Console.ReadLine();

// 2. Solicitar y capturar el Apellido
Console.Write("Ingrese el apellido: ");
string apellido = Console.ReadLine();

// 3. Solicitar y capturar la Categoría
Console.Write("Ingrese la categoría (ej. Auxiliar, Profesional, Licenciado): ");
string categoria = Console.ReadLine();

// 4. Validar que no hayan ingresado datos en blanco (buena práctica)
if (!string.IsNullOrWhiteSpace(nombre) && 
    !string.IsNullOrWhiteSpace(apellido) && 
    !string.IsNullOrWhiteSpace(categoria))
{
    // 5. Crear el objeto con los datos ingresados
    Enfermero nuevoEnfermero = new Enfermero(nombre, edad, apellido, categoria);
    
    // 6. Guardarlo en tu lista existente
    listaEnfermeros.Add(nuevoEnfermero);
    
    Console.WriteLine("\n¡Enfermero registrado y guardado con éxito!");
}
else
{
    Console.WriteLine("\n[Error] No se pudo registrar. Todos los campos son obligatorios.");
}