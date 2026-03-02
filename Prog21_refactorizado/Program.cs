using System;
using System.Collections.Generic;

namespace ProgramacioEstructurada21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = 0;

            // Validar cantidad de personas
            while (true)
            {
                Console.WriteLine("Ingrese la cantidad de personas a comparar:");

                if (int.TryParse(Console.ReadLine(), out cantidadPersonas) && cantidadPersonas >= 1)
                    break;

                Console.WriteLine("¡ADVERTENCIA! Solo se puede ingresar números que sean mayores o iguales a 1.");
            }

            // Caso especial
            if (cantidadPersonas == 1)
            {
                string nombrePersona = ValidarNombre();
                int edadPersona = ValidarEdad();

                if (edadPersona < 18)
                    Console.WriteLine(nombrePersona + " es menor de edad");
                else
                    Console.WriteLine(nombrePersona + " es mayor de edad");
            }
            else
            {
                List<string> nombres = new List<string>();
                List<int> edades = new List<int>();

                for (int i = 0; i < cantidadPersonas; i++)
                {
                    Console.WriteLine($"\nPersona número {i + 1}:");
                    nombres.Add(ValidarNombre());
                    edades.Add(ValidarEdad());
                }

                // Lista general
                Console.WriteLine("\nLista General:");
                MostrarLista(nombres, edades);

                // Clasificación
                List<string> mayores = new List<string>();
                List<int> edadesMayores = new List<int>();

                List<string> menores = new List<string>();
                List<int> edadesMenores = new List<int>();

                for (int i = 0; i < nombres.Count; i++)
                {
                    if (edades[i] >= 18)
                    {
                        mayores.Add(nombres[i]);
                        edadesMayores.Add(edades[i]);
                    }
                    else
                    {
                        menores.Add(nombres[i]);
                        edadesMenores.Add(edades[i]);
                    }
                }

                if (mayores.Count > 0)
                {
                    Console.WriteLine("\nPersonas Mayores:");
                    MostrarLista(mayores, edadesMayores);
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\nPersonas Menores:");
                    MostrarLista(menores, edadesMenores);
                }
            }
        }

        // Función 1: Validar nombre
        static string ValidarNombre()
        {
            string nombrePersona;
            while (true)
            {
                Console.WriteLine("Ingrese el nombre de la persona:");
                nombrePersona = Console.ReadLine();

                bool nombreValido = true;

                if (string.IsNullOrWhiteSpace(nombrePersona))
                    nombreValido = false;
                else
                {
                    foreach (char c in nombrePersona)
                    {
                        if (!char.IsLetter(c) && c != ' ')
                        {
                            nombreValido = false;
                            break;
                        }
                    }
                }

                if (nombreValido)
                    return nombrePersona;

                Console.WriteLine("¡ADVERTENCIA! El nombre no es correcto. Solo se puede ingresar letras.");
            }
        }

        // Función 2: Validar edad
        static int ValidarEdad()
        {
            int edadPersona;
            while (true)
            {
                Console.WriteLine("Ingrese la edad de la persona:");

                if (int.TryParse(Console.ReadLine(), out edadPersona) && edadPersona >= 0)
                    return edadPersona;

                Console.WriteLine("¡ADVERTENCIA! La edad no es correcta. Solo se pueden ingresar números que sean mayores o iguales a 0.");
            }
        }

        // Procedimiento: Mostrar lista
        static void MostrarLista(List<string> nombres, List<int> edades)
        {
            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine(nombres[i] + " - " + edades[i]);
            }
        }
    }
}