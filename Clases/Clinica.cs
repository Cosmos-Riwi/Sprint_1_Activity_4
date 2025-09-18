namespace Actividad_sprint_1_activity_4
{
    public class Clinica
    {
        public string NombrePaciente { get; set; }
        public string Especialidad { get; set; }
        public DateTime FechaCita { get; set; }

        public void RegistrarCita()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ingrese el nombre del paciente:");
            NombrePaciente = Console.ReadLine();
            Console.WriteLine("Ingrese la especialidad:");
            Especialidad = Console.ReadLine();
            FechaCita = ValidarFecha();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cita registrada con éxito.\n");
        }

        public void ConsultarCita()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Paciente: {NombrePaciente}");
            Console.WriteLine($"Especialidad: {Especialidad}");
            Console.WriteLine($"Fecha de la cita: {FechaCita:yyyy-MM-dd}");
        }

        public void DiasFaltantes()
        {
            TimeSpan diferencia = FechaCita.Date - DateTime.Now.Date;
            Console.ForegroundColor = ConsoleColor.Cyan;
            if (diferencia.Days >= 0)
                Console.WriteLine($"Faltan {diferencia.Days} días para la cita.");
            else
                Console.WriteLine("La cita ya pasó.");
        }

        private DateTime ValidarFecha()
        {
            DateTime fecha;
            while (true)
            {
                Console.WriteLine("Ingrese la fecha de la cita (yyyy-MM-dd):");
                if (DateTime.TryParse(Console.ReadLine(), out fecha) && fecha.Date >= DateTime.Now.Date)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese una fecha válida (igual o posterior a hoy).");
                Console.ForegroundColor = ConsoleColor.Red;
            }
            return fecha;
        }
    }
}
