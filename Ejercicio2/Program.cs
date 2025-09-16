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
            const int MAX_ATTEMPTS = 3;
            int option = 0, x = 0, y = 0, result = 0;
            int option_attempts = 0, x_attempts = 0, y_attempts = 0;

            while(option_attempts < MAX_ATTEMPTS)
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
                    option_attempts++;
                    GetCalcMaxAttempts(option_attempts, MAX_ATTEMPTS);
                    continue;
                }

                if (option < 1 || option > 4)
                {
                    Console.WriteLine("====================================");
                    Console.WriteLine("Error: Elige entre los números que aparecen entre llaves {1-4}");
                    option_attempts++;
                    GetCalcMaxAttempts(option_attempts, MAX_ATTEMPTS);
                    continue;
                }

                break;
            }

            if(option_attempts >= MAX_ATTEMPTS)
            {
                Console.WriteLine("Máximo de intentos alcanzados");
                return;
            }

            Console.WriteLine("====================================");
            Console.WriteLine($"Ahora ingresa 2 números para continuar la operación seleccionada ( {GetOperationName(option)} )");

            while(x_attempts < MAX_ATTEMPTS)
            {
                Console.Write("Ingresa el primer número: ");
                Console.WriteLine();
                if (!int.TryParse(Console.ReadLine(), out x))
                {
                    Console.WriteLine("Error: solo se pueden ingresar números");
                    x_attempts++;
                    GetCalcMaxAttempts(x_attempts, MAX_ATTEMPTS);
                    continue;
                }

                break;
            };

            if (x_attempts >= MAX_ATTEMPTS)
            {
                Console.WriteLine("Máximo de intentos alcanzados");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                return;
            }

            while (y_attempts < MAX_ATTEMPTS)
            {

                Console.Write("Ingresa el segundo número: ");
                Console.WriteLine();
                if (!int.TryParse(Console.ReadLine(), out y))
                {
                    Console.WriteLine("Error: solo se pueden ingresar números enteros o con decimales");
                    y_attempts++;
                    GetCalcMaxAttempts(y_attempts, MAX_ATTEMPTS);
                    continue;
                }

                if(option == 4 && y == 0)
                {
                    Console.WriteLine("Error: Recuerda que no puedes dividir entre 0 o multiplicar por 0");
                    y_attempts++;
                    GetCalcMaxAttempts(y_attempts, MAX_ATTEMPTS);
                    continue;
                }

                Console.WriteLine();
                break;
            };

            if(y_attempts >= MAX_ATTEMPTS)
            {
                Console.WriteLine("Máximo de intentos alcanzados");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                return;
            }

            Console.WriteLine("====================================");
            Console.WriteLine("EL RESULTADO DE LA OPERACIÓN ES: ");
            result = calc(option, x, y);

            Console.WriteLine($"{GetOperationName(option)}): {x} {GetOperationSymbol(option)} {y} = {result}");
            Console.Write(result);
        }

        static int GetCalcMaxAttempts (int currentAttempts, int maxAttempts)
        {
            int remainingAttempts = maxAttempts - currentAttempts;

            if(remainingAttempts > 0)
            {
                Console.WriteLine($"Número de intentos {remainingAttempts}");
                Console.ReadKey();
            } else
            {
                Console.WriteLine("Haz alcanzado el máximo de intentos permitidos");
                Console.WriteLine("Presiona cualquier tecla para continuar...");
                Console.ReadKey();
            }

             return remainingAttempts;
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

        static string GetOperationName (int option)
        {
            string operationName = "";

            switch (option)
            {
                case 1:
                    operationName = "Suma";
                    break;

                case 2:
                    operationName = "Resta";
                    break;

                case 3:
                    operationName = "Multiplicación";
                    break;

                case 4:
                    operationName = "División";
                    break;

                default:
                    operationName = "No se reconoce la opción";
                    break;
            }

            return operationName;
        }

        static string GetOperationSymbol (int option)
        {
            string selectSymbol = "";

            switch(option)
            {
                case 1:
                    selectSymbol = "+";
                    break;
                case 2:
                    selectSymbol = "-";
                    break;
                case 3:
                    selectSymbol = "*";
                    break;
                case 4:
                    selectSymbol = "/";
                    break;
            }

            return selectSymbol;
        }
    }
}