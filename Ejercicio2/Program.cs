using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            selectOption();

            Console.ReadKey();
        }

        static void selectOption ()
        {
            int option = 0, x = 0, y = 0, resultado = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("Elige que operación deseas realizar: ");
                Console.WriteLine("====================================");
                Console.WriteLine("1.- suma");
                Console.WriteLine("2.- resta");
                Console.WriteLine("3.- multiplicación");
                Console.WriteLine("4.- división");
                Console.WriteLine("====================================");

                Console.WriteLine("Elige la opción correcta {1-4}");

                if(!int.TryParse(Console.ReadLine(), out option))
                {
                    Console.WriteLine("Error: solo se pueden ingresar números");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                if (option < 1 || option > 4)
                {
                    Console.WriteLine("Error: Elige entre los números que aparecen entre llaves {1-4}");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey(); continue;
                }

                break;
            } while (true);

            Console.WriteLine("====================================");
            Console.WriteLine("Ahora ingresa 2 números para continuar la operación");

            do
            {
                Console.Write("Ingresa el primer número: ");
                Console.WriteLine();
                if (!int.TryParse(Console.ReadLine(), out x))
                {
                    Console.WriteLine("Error: solo se pueden ingresar números enteros o con decimales");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                break;
            } while (true);

            do
            {

                Console.Write("Ingresa el segundo número: ");
                Console.WriteLine();
                if (!int.TryParse(Console.ReadLine(), out y))
                {
                    Console.WriteLine("Error: solo se pueden ingresar números enteros o con decimales");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                if(option == 4 && y == 0)
                {
                    Console.WriteLine("Error: Recuerda que no puedes dividir entre 0 o multiplicar por 0");
                    Console.WriteLine("Presiona cualquier tecla para continuar...");
                    Console.ReadKey(); continue;
                }

                Console.WriteLine();
                break;
            } while (true);

            Console.WriteLine("====================================");

            resultado = calc(option, x, y);

            Console.WriteLine("El resultado de la operación es: ");
            Console.Write(resultado);
        }

        static int calc (int option, int x, int y)
        {
            int resultado = 0;
            switch(option)
            {
                case 1:
                    resultado = x + y;
                break;

                case 2:
                    resultado = x - y;
                break;

                case 3:
                    resultado = x * y;
                break;

                case 4:
                    resultado = x / y;
                break;
            }

            return resultado;
        }
    }
}