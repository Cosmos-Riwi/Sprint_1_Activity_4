namespace Actividad_sprint_1_activity_4
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Grado { get; set; }

        public void RegistrarEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Ingrese el nombre del estudiante: ");
            Nombre = Console.ReadLine();
            Edad = ValidarNumero("edad del estudiante: ");
            Console.Write("Ingrese el grado del estudiante: ");
            Grado = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Estudiante registrado con éxito.\n");
        }

        public void MostrarEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("\nInformación del estudiante: ");
            Console.Write($"Nombre: {Nombre}");
            Console.Write($"Edad: {Edad}");
            Console.Write($"Grado: {Grado}");
        }

        private int ValidarNumero(string tipo)
        {
            int numero;
            while (true)
            {
                Console.Write($"Ingrese la {tipo}:");
                if (int.TryParse(Console.ReadLine(), out numero) && numero > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Por favor ingrese un número válido.");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            return numero;
        }
    }
}