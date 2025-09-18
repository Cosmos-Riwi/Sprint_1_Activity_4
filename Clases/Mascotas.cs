namespace Actividad_sprint_1_activity_4
{
    public class Mascota
    {
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public int Edad { get; set; }

        public void RegistrarMascota()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Ingrese el nombre de la mascota:");
            Nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la especie de la mascota:");
            Especie = Console.ReadLine();
            Edad = ValidarNumero("edad");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Mascota registrada con éxito.\n");
        }

        public void ConsultarMascota()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Especie: {Especie}");
            Console.WriteLine($"Edad: {Edad} años");
        }

        public void SaberSiEsCachorro()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            if (Edad < 2)
                Console.WriteLine("Es un cachorro.");
            else
                Console.WriteLine("No es un cachorro.");
        }

        private int ValidarNumero(string tipo)
        {
            int numero;
            while (true)
            {
                Console.WriteLine($"Ingrese {tipo}:");
                if (int.TryParse(Console.ReadLine(), out numero) && numero >= 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese un número válido.");
                Console.ForegroundColor = ConsoleColor.DarkGreen;
            }
            return numero;
        }
    }
}