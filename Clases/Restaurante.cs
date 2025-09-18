namespace Actividad_sprint_1_activity_4
{
    public class Restaurante
    {
        public int NumeroMesa { get; set; }
        public List<(string NombrePlato, double Precio)> Platos { get; set; } = new List<(string, double)>();

        public void RegistrarPedido()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            NumeroMesa = ValidarNumero("número de mesa");

            string continuar;
            do
            {
                Console.WriteLine("Ingrese el nombre del plato:");
                string plato = Console.ReadLine();
                double precio = ValidarPrecio();
                Platos.Add((plato, precio));

                Console.WriteLine("¿Desea agregar otro plato? (s/n):");
                continuar = Console.ReadLine().ToLower();
            } while (continuar == "s");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Pedido registrado con éxito.\n");
        }

        public void CalcularTotal()
        {
            double total = 0;
            foreach (var p in Platos) total += p.Precio;

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"El total del pedido es: {total:C}");
        }

        public void MostrarPedido()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Mesa: {NumeroMesa}");
            foreach (var p in Platos)
            {
                Console.WriteLine($"Plato: {p.NombrePlato} - Precio: {p.Precio:C}");
            }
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
                Console.ForegroundColor = ConsoleColor.Red;
            }
            return numero;
        }

        private double ValidarPrecio()
        {
            double precio;
            while (true)
            {
                Console.WriteLine("Ingrese el precio del plato:");
                if (double.TryParse(Console.ReadLine(), out precio) && precio > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese un precio válido mayor a 0.");
                Console.ForegroundColor = ConsoleColor.Red;
            }
            return precio;
        }
    }
}
