namespace Misistema.Modelos
{
    public abstract class Turno: IiCita //acá "heredamos" de la interfaz IiCita.
    {
        
        protected string Paciente {get; set;}
        protected string MedicoDelTurno {get; set;}
        public string Lugar {get; set;}
        public DateTime Fecha {get; set;}
        public TimeOnly Hora {get; set;}

        public string Nombre {get; set;} //agrego esta propiedad para poder usarla en los metodos de la interfaz, y que se dispare el mensaje con el nombre del paciente o del medico segun corresponda.
        protected Turno(DateTime fecha, TimeOnly hora, string lugar, string paciente, string medicodelturno)
        {
            Fecha = fecha;
            Hora = hora;
            Lugar = lugar;
            Paciente = paciente;
            MedicoDelTurno = medicodelturno;
        }
        public void AgendarTurno()      //creo los metodos que se dispararan de las clases "medico" y "paciente".
        {
            Console.WriteLine($"Turno agendado para el {Fecha.ToShortDateString()} a las {Hora} en {Lugar} con el Dr. {MedicoDelTurno} para el paciente {Paciente}.");
        }
         public void CancelarTurno()
        {
            Console.WriteLine($"{Nombre} ha cancelado el turno médico.");
        }
        public void ConfirmarTurno()
        {
            Console.WriteLine($"{Nombre} ha confirmado su turno médico.");
        }
         public void SolicitarTurno()
        {
            Console.WriteLine($"{Nombre} ha solicitado un turno médico.");
        }

        internal class ConfirmarTurno
        {
        }
    }
    
}
//tengo que hacerlo andar por partes y verificar que funcionen por si solaas antes de querer que articulen entre ellas,
// por ejemplo, primero hago que el paciente solicite un turno, luego que lo confirme, luego que el medico lo atienda,
// y asi sucesivamente. De esta manera me aseguro que cada clase y cada metodo funcionan correctamente antes de integrarlos entre si.