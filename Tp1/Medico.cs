namespace Misistema.Modelos
{
    public class Medico : Persona
    {
        public Especialidad EspecialidadMedica { get; set; }

        public Medico(string nombre, int edad, Especialidad especialidad) : base(nombre, edad)
        {
            EspecialidadMedica = especialidad;
        }
        public override void Saludar()
        {
            base.Saludar();
            Presentarse();
        }
    
        public void Presentarse()
        {
            Console.WriteLine($"Soy especialista en {EspecialidadMedica}. ¿En qué puedo ayudarle?");
        }
        public void AtenderTurnos()
        {
            Console.WriteLine($"El Dr. {Nombre} especialista en {EspecialidadMedica} está atendiendo en su consultorio.");
        }
        Turno.AgendarTurno();
        Turno.CancelarTurno();
        Turno.AtenderPaciente();
    }
}