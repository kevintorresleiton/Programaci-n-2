namespace Misistema.Modelos
{
    public class TurnoConsulta : turno
    {
        public Paciente Paciente { get; set; }
        public Consulta Consulta { get; set; }
        public Enfermero Enfermero { get; set; }
        public Especialidad Especialidad { get; set; }
        public DateTime Fecha { get; set; }

        public TurnoConsulta(Paciente paciente, Consulta consulta, Enfermero enfermero, Especialidad especialidad, DateTime fecha)
        {
            Paciente = paciente;
            Consulta = consulta;
            Enfermero = enfermero;
            Especialidad = especialidad;
            Fecha = fecha;
        }

        public void ConfirmarTurno()
        {
            Console.WriteLine($"Turno confirmado para {Paciente.Nombre} en la especialidad de {Especialidad} el día {Fecha.ToShortDateString()}.");
        }

        public void AtenderPaciente()
        {
            Console.WriteLine($"{Enfermero.Nombre} está atendiendo a {Paciente.Nombre} en la consulta de {Especialidad}.");
        }
    }
}