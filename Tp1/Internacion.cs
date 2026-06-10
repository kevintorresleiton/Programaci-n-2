namespace Misistema.Modelos
{
    



public class Internacion 
{
    public Diagnostico diagnostico { get; set; }
    public complejidadInternacion NivelComplejidad { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaAlta { get; set; }
    public string Habitacion { get; set; }
    
    
    void RegistrarAlta()
    {
        if (diagnostico == Diagnostico.Bueno)
        {
            FechaAlta = DateTime.Now+TimeSpan.FromDays(1);
            
            Console.WriteLine("El paciente ha sido dado de alta.");
        }
        if( diagnostico == Diagnostico.Regular)
        {
            FechaAlta = DateTime.Now+TimeSpan.FromDays(3);
            Console.WriteLine("El paciente ha sido dado de alta.");
        }
        if (diagnostico == Diagnostico.Malo)
        {
            FechaAlta = DateTime.Now+TimeSpan.FromDays(7);

            Console.WriteLine("El paciente no puede ser dado de alta debido a su diagnóstico.");
        }
    }
    void Complejidad(Enfermero enfermero)
    {
        if (NivelComplejidad == complejidadInternacion.Bajo)
        {
            enfermero.Categoria = CategoriaEnfermero.Junior;
            Console.WriteLine("El paciente tiene un nivel de complejidad bajo.");
        }
        if (NivelComplejidad == complejidadInternacion.Medio)
        {
            enfermero.Categoria = CategoriaEnfermero.Senior;
            Console.WriteLine("El paciente tiene un nivel de complejidad medio.");
        }
        if (NivelComplejidad == complejidadInternacion.Alto)
        {
            enfermero.Categoria = CategoriaEnfermero.Master;
            Console.WriteLine("El paciente tiene un nivel de complejidad alto.");
        }
    } 
}
}