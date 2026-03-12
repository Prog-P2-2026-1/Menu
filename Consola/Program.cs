namespace Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string opcion = "";
            while(opcion != "0")
            {
                MostrarMenu();
                opcion = PedirTexto("Ingrese una opcion --> ");

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        OpcionSuma();
                        break;
                    case "2":
                        Console.Clear();
                        OpcionResta();
                        break;
                    case "3":
                        Console.Clear();
                        OpcionMultiplicar();
                        break;
                    case "0":
                        Console.WriteLine("Saliendo");
                        break;
                    default:
                        MostrarError("Opcion incorrecta.");
                        break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("MENU");
            Console.WriteLine("1 - Suma");
            Console.WriteLine("2 - Resta");
            Console.WriteLine("3 - Multiplicacion");
            Console.WriteLine("0 - Salir");
        }

        static string PedirTexto(string mensaje)
        {
            Console.Write(mensaje);
            string datos = Console.ReadLine();
            return datos;
        }

        static int PedirEntero(string mensaje)
        {
            Console.Write(mensaje);
            string numTexto = Console.ReadLine();
            int numero = 0;

            while (!int.TryParse(numTexto, out numero))
            {
                MostrarError("--- ERROR ---");
                Console.Write($"Ingreso incorrecto. {mensaje}");
                numTexto = Console.ReadLine();
            }

            return numero;
        }

        static void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = ConsoleColor.Gray;
        }

        static void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = ConsoleColor.Gray;
        }

        static void OpcionSuma()
        {
            Console.WriteLine("Suma");
            Console.WriteLine();

            int num1 = PedirEntero("Ingrese un numero: ");
            int num2 = PedirEntero("Ingrese otro numero: ");
            Console.WriteLine($"La suma de ambos es {num1 + num2}");
            PressToContinue();
        }

        static void OpcionResta()
        {
            Console.WriteLine("Resta");
            Console.WriteLine();

            int num1 = PedirEntero("Ingrese un numero: ");
            int num2 = PedirEntero("Ingrese otro numero: ");
            Console.WriteLine($"La resta de ambos es {num1 - num2}");
            PressToContinue();
        }

        static void OpcionMultiplicar()
        {
            Console.WriteLine("Multiplicación");
            Console.WriteLine();

            int num1 = PedirEntero("Ingrese un numero: ");
            int num2 = PedirEntero("Ingrese otro numero: ");
            Console.WriteLine($"El producto de ambos es {num1 * num2}");
            PressToContinue();
        }

        static void PressToContinue()
        {
            Console.WriteLine();
            Console.WriteLine("Presione una tecla para volver al menu");
            Console.ReadKey();
        }
    }
}
