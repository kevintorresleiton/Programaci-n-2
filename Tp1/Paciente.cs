namespace Misistema.Modelos
{
 public class Paciente : Persona
    {
        public string HistoriaClinica {get; set;}

        public Paciente(string nombre, int edad, string historiaClinica) : base(nombre, edad)
        {
            HistoriaClinica = historiaClinica;
        }
        public void SolicitarTurno()
        {
            Console.WriteLine($"{Nombre} ha solicitado un turno médico.");
        }

        public void DecirNumeroHistoriaClinica()
        {
            Console.WriteLine($"Mi número de historia clínica es: {HistoriaClinica}");
        }
        public void UltimoEstudio()
        {
                Console.WriteLine($"El último estudio realizado fue: ");
        }
        Turno.ConfirmarTurno();
    }   
}