namespace Actividad_sprint_1_activity_4
{
    public class Banco
    {
        public string NumeroCuenta { get; set; }
        public string NombrePropietario { get; set; }
        public double Saldo { get; set; }

        public void AbrirCuenta()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Ingrese el número de cuenta:");
            NumeroCuenta = Console.ReadLine();
            Console.WriteLine("Ingrese el nombre del propietario:");
            NombrePropietario = Console.ReadLine();
            Saldo = 0;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cuenta abierta con éxito.\n");
        }

        public void ConsultarSaldo()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nSaldo actual de la cuenta {NumeroCuenta}: {Saldo:C}");
        }

        public void DepositarDinero()
        {
            double deposito = ValidarPrecio();
            Saldo += deposito;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Depósito realizado con éxito. Nuevo saldo: {Saldo:C}");
        }

        public void RetirarDinero()
        {
            double retiro = ValidarPrecio();
            if (retiro <= Saldo)
            {
                Saldo -= retiro;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Retiro exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Fondos insuficientes.");
            }
        }

        private double ValidarPrecio()
        {
            double valor;
            while (true)
            {
                Console.WriteLine("Ingrese un valor mayor a 0:");
                if (double.TryParse(Console.ReadLine(), out valor) && valor > 0)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ingrese un número válido.");
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            return valor;
        }
    }
}
