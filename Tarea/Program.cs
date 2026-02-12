using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int cantidadPersonas = 0;

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidadPersonas) && cantidadPersonas >= 1)
            {
                break;
            }
            else
            {
                Console.WriteLine("Error: ingrese un número válido mayor o igual a 1.");
            }
        }

        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\nPersona {i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad;

            while (true)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine();

                if (int.TryParse(entradaEdad, out edad) && edad >= 0)
                {
                    edades.Add(edad);
                    break;
                }
                else
                {
                    Console.WriteLine("Error: ingrese una edad válida.");
                }
            }
        }

        if (cantidadPersonas == 1)
        {
            Console.WriteLine("\nResultado:");
            Console.WriteLine($"{nombres[0]} - {edades[0]} años");

            if (edades[0] >= 18)
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es menor de edad.");
            }
        }
        else
        {
            Console.WriteLine("\nLista general:");
            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }


            List<string> mayores = new List<string>();
            List<string> menores = new List<string>();

            for (int i = 0; i < edades.Count; i++)
            {
                if (edades[i] >= 18)
                {
                    mayores.Add($"{nombres[i]} - {edades[i]} años");
                }
                else
                {
                    menores.Add($"{nombres[i]} - {edades[i]} años");
                }
            }


            if (mayores.Count > 0)
            {
                Console.WriteLine("\nMayores de edad:");
                foreach (string persona in mayores)
                {
                    Console.WriteLine(persona);
                }
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\nMenores de edad:");
                foreach (string persona in menores)
                {
                    Console.WriteLine(persona);
                }
            }
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
