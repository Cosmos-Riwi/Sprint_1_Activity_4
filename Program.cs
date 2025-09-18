using Actividad_sprint_1_activity_4; // Abarca todos los ejercicios

namespace Ejercicios
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Menú de Ejercicios - Sprint 1";
            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nElige una opción (1-10) o 0 para salir: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": SubmenuEstudiante(); break;
                    case "2": SubmenuBanco(); break;
                    case "3": SubmenuTienda(); break;
                    case "4": SubmenuBiblioteca(); break;
                    case "5": SubmenuRestaurante(); break;
                    case "6": SubmenuParqueadero(); break;
                    case "7": SubmenuCine(); break;
                    case "8": SubmenuMascotas(); break;
                    case "9": SubmenuHotel(); break;
                    case "10": SubmenuClinica(); break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nSaliendo del programa... ¡Hasta luego!");
                        salir = true;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("⚠️ Opción no válida, intenta de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("\nPresiona cualquier tecla para volver al menú principal...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        // ========== MENÚ PRINCIPAL ==========
        static void MostrarMenu()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=========================================");
            Console.WriteLine("        MENÚ PRINCIPAL - EJERCICIOS       ");
            Console.WriteLine("=========================================\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. Estudiante");
            Console.WriteLine("2. Banco");
            Console.WriteLine("3. Tienda");
            Console.WriteLine("4. Biblioteca");
            Console.WriteLine("5. Restaurante");
            Console.WriteLine("6. Parqueadero");
            Console.WriteLine("7. Cine");
            Console.WriteLine("8. Mascotas");
            Console.WriteLine("9. Hotel");
            Console.WriteLine("10. Clínica");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n0. Salir");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // ========= SUBMENÚS DE CADA EJERCICIO ==========

        static void SubmenuEstudiante()
        {
            var estudiante = new Estudiante();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ ESTUDIANTE ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar estudiante");
                Console.WriteLine("2. Mostrar estudiante");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": estudiante.RegistrarEstudiante(); break;
                    case "2": estudiante.MostrarEstudiante(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuBanco()
        {
            var cuenta = new Banco();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ BANCO ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Abrir cuenta");
                Console.WriteLine("2. Consultar saldo");
                Console.WriteLine("3. Depositar dinero");
                Console.WriteLine("4. Retirar dinero");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": cuenta.AbrirCuenta(); break;
                    case "2": cuenta.ConsultarSaldo(); break;
                    case "3": cuenta.DepositarDinero(); break;
                    case "4": cuenta.RetirarDinero(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuTienda()
        {
            var producto = new Tienda();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ TIENDA ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar producto");
                Console.WriteLine("2. Consultar producto");
                Console.WriteLine("3. Vender producto");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": producto.RegistrarProducto(); break;
                    case "2": producto.ConsultarProducto(); break;
                    case "3": producto.VenderProducto(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuBiblioteca()
        {
            var libro = new Biblioteca();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ BIBLIOTECA ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Consultar libro");
                Console.WriteLine("3. Saber si es largo");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": libro.RegistrarLibro(); break;
                    case "2": libro.ConsultarLibro(); break;
                    case "3": libro.SaberSiEsLargo(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuRestaurante()
        {
            var restaurante = new Restaurante();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ RESTAURANTE ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar pedido");
                Console.WriteLine("2. Mostrar pedido");
                Console.WriteLine("3. Calcular total");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": restaurante.RegistrarPedido(); break;
                    case "2": restaurante.MostrarPedido(); break;
                    case "3": restaurante.CalcularTotal(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuParqueadero()
        {
            var parqueadero = new Parqueadero();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ PARQUEADERO ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar entrada");
                Console.WriteLine("2. Registrar salida");
                Console.WriteLine("3. Calcular pago");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": parqueadero.RegistrarEntrada(); break;
                    case "2": parqueadero.RegistrarSalida(); break;
                    case "3": parqueadero.CalcularPago(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuCine()
        {
            var cine = new Cine();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ CINE ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar película");
                Console.WriteLine("2. Consultar película");
                Console.WriteLine("3. Saber si es larga");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": cine.RegistrarPelicula(); break;
                    case "2": cine.ConsultarPelicula(); break;
                    case "3": cine.SaberSiEsLarga(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuMascotas()
        {
            var mascota = new Mascota();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ MASCOTAS ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar mascota");
                Console.WriteLine("2. Consultar mascota");
                Console.WriteLine("3. Saber si es cachorro");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": mascota.RegistrarMascota(); break;
                    case "2": mascota.ConsultarMascota(); break;
                    case "3": mascota.SaberSiEsCachorro(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuHotel()
        {
            var hotel = new Hotel();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ HOTEL ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar reserva");
                Console.WriteLine("2. Consultar reserva");
                Console.WriteLine("3. Calcular costo total");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": hotel.RegistrarReserva(); break;
                    case "2": hotel.ConsultarReserva(); break;
                    case "3": hotel.CalcularCosto(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }

        static void SubmenuClinica()
        {
            var clinica = new Clinica();
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n--- MENÚ CLÍNICA ---");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("1. Registrar cita");
                Console.WriteLine("2. Consultar cita");
                Console.WriteLine("3. Días faltantes");
                Console.WriteLine("0. Volver al menú principal");
                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": clinica.RegistrarCita(); break;
                    case "2": clinica.ConsultarCita(); break;
                    case "3": clinica.DiasFaltantes(); break;
                    case "0": volver = true; break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

                if (!volver) { Console.WriteLine("Presiona una tecla..."); Console.ReadKey(); }
            }
        }
    }
}
