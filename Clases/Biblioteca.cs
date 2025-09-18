namespace Actividad_sprint_1_activity_4
{
    public class Biblioteca
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Paginas { get; set; }

        public void RegistrarLibro()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Ingrese el título del libro:");
            Titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el autor del libro:");
            Autor = Console.ReadLine();
            Paginas = ValidarNumero("páginas");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Libro registrado con éxito.\n");
        }

        public void ConsultarLibro()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Páginas: {Paginas}");
        }

        public void SaberSiEsLargo()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            if (Paginas > 300)
                Console.WriteLine("Este libro tiene más de 300 páginas.");
            else
                Console.WriteLine("Este libro tiene 300 páginas o menos.");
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
                Console.ForegroundColor = ConsoleColor.DarkCyan;
            }
            return numero;
        }
    }
}