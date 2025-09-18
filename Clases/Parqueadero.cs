namespace Actividad_sprint_1_activity_4
{
    public class Parqueadero
    {
        public string Placa { get; set; }
        public string Marca { get; set; }
        public DateTime HoraEntrada { get; set; }

        public void RegistrarEntrada()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Ingrese la placa del vehículo:");
            Placa = Console.ReadLine();
            Console.WriteLine("Ingrese la marca del vehículo:");
            Marca = Console.ReadLine();
            HoraEntrada = DateTime.Now;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Vehículo {Marca} registrado a las {HoraEntrada:HH:mm}\n");
        }

        public void RegistrarSalida()
        {
            if (HoraEntrada == default)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Debe registrar primero la entrada del vehículo.");
                return;
            }

            DateTime horaSalida = DateTime.Now;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Hora de salida: {horaSalida:HH:mm}");
            TimeSpan tiempoUso = horaSalida - HoraEntrada;
            Console.WriteLine($"Tiempo de uso: {tiempoUso.Hours} horas y {tiempoUso.Minutes} minutos.");
        }

        public void CalcularPago()
        {
            if (HoraEntrada == default)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Debe registrar primero la entrada del vehículo.");
                return;
            }

            TimeSpan tiempoUso = DateTime.Now - HoraEntrada;
            double costo = Math.Ceiling(tiempoUso.TotalHours) * 5; // 5 unidades por hora redondeada
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Debe pagar: {costo:C}");
        }
    }
}