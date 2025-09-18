namespace Actividad_sprint_1_activity_4
{
    public class Cine
    {
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int Duracion { get; set; }

        public void RegistrarPelicula()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Ingrese el título de la película:");
            Titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el género de la película:");
            Genero = Console.ReadLine();
            Duracion = ValidarNumero("duración en minutos");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Película registrada con éxito.\n");
        }

        public void ConsultarPelicula()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Género: {Genero}");
            Console.WriteLine($"Duración: {Duracion} minutos");
        }

        public void SaberSiEsLarga()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            if (Duracion > 120)
                Console.WriteLine("La película es larga.");
            else
                Console.WriteLine("La película no es tan larga.");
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
    }
}