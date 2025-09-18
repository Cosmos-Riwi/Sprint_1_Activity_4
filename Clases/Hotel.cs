namespace Actividad_sprint_1_activity_4
{
    public class Hotel
    {
        public int NumeroHabitacion { get; set; }
        public string NombreHuesped { get; set; }
        public int Noches { get; set; }
        public double PrecioPorNoche { get; set; }

        public void RegistrarReserva()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            NumeroHabitacion = ValidarNumero("número de habitación");
            Console.WriteLine("Ingrese el nombre del huésped:");
            NombreHuesped = Console.ReadLine();
            Noches = ValidarNumero("cantidad de noches");
            PrecioPorNoche = ValidarPrecio();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Reserva registrada con éxito.\n");
        }

        public void ConsultarReserva()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Número de habitación: {NumeroHabitacion}");
            Console.WriteLine($"Huésped: {NombreHuesped}");
            Console.WriteLine($"Noches: {Noches}");
            Console.WriteLine($"Precio por noche: {PrecioPorNoche:C}");
        }

        public void CalcularCosto()
        {
            double costoTotal = Noches * PrecioPorNoche;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"El costo total de la estadía es: {costoTotal:C}");
        }

        private int ValidarNumero(string tipo)
        {
            int numero;
            while (true)
            {
                Console.WriteLine($"Ingrese {tipo}:");
                if (int.TryParse(Console.ReadLine(), out numero) && numero > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese un número válido.");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            return numero;
        }

        private double ValidarPrecio()
        {
            double precio;
            while (true)
            {
                Console.WriteLine("Ingrese el precio por noche:");
                if (double.TryParse(Console.ReadLine(), out precio) && precio > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese un precio válido mayor a 0.");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            return precio;
        }
    }
}
