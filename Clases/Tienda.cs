namespace Actividad_sprint_1_activity_4
{
    public class Tienda
    {
        public string NombreProducto { get; set; }
        public double Precio { get; set; }
        public int Stock { get; set; }

        public void RegistrarProducto()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ingrese el nombre del producto:");
            NombreProducto = Console.ReadLine();
            Precio = ValidarPrecio();
            Stock = ValidarNumero("stock");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Producto registrado con éxito.\n");
        }

        public void ConsultarProducto()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Producto: {NombreProducto}");
            Console.WriteLine($"Precio: {Precio:C}");
            Console.WriteLine($"Stock disponible: {Stock}");
        }

        public void VenderProducto()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("¿Cuántos productos desea vender?");
            int cantidad = ValidarNumero("cantidad a vender");
            if (cantidad <= Stock)
            {
                Stock -= cantidad;
                double total = cantidad * Precio;
                Console.WriteLine($"Venta realizada. Total: {total:C}. Stock restante: {Stock}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No hay suficiente stock para realizar la venta.");
            }
        }

        private double ValidarPrecio()
        {
            double precio;
            while (true)
            {
                Console.WriteLine("Ingrese el precio del producto:");
                if (double.TryParse(Console.ReadLine(), out precio) && precio > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Por favor ingrese un precio válido mayor que 0.");
                Console.ForegroundColor = ConsoleColor.Red;
            }
            return precio;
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
                Console.ForegroundColor = ConsoleColor.Green;
            }
            return numero;
        }
    }
}
