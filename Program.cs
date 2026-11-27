
using System;

class Program
{
    static void Main()
    {
        string[] nombres = new string[10];
        double[] promedios = new double[10];

        double practica, parcial, examen;
        int aprobados = 0;
        int reprobados = 0;

        Console.WriteLine("====================================");
        Console.WriteLine(" SISTEMA DE EVALUACION DE ESTUDIANTES");
        Console.WriteLine("====================================");

        // Registro de estudiantes
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("\nEstudiante " + (i + 1));

            Console.Write("Ingrese el nombre: ");
            nombres[i] = Console.ReadLine();

            Console.Write("Ingrese la nota de practica: ");
            practica = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la nota del parcial: ");
            parcial = double.Parse(Console.ReadLine());

            Console.Write("Ingrese la nota del examen final: ");
            examen = double.Parse(Console.ReadLine());

            // Calcular promedio
            promedios[i] = (practica + parcial + examen) / 3;

            // Determinar aprobación
            if (promedios[i] >= 70)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        // Mostrar resultados
        Console.WriteLine("\n====================================");
        Console.WriteLine("       REPORTE DE CALIFICACIONES");
        Console.WriteLine("====================================");

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine("\nEstudiante: " + nombres[i]);
            Console.WriteLine("Promedio: " + promedios[i].ToString("F2"));

            if (promedios[i] >= 70)
            {
                Console.WriteLine("Resultado: APROBADO");
            }
            else
            {
                Console.WriteLine("Resultado: REPROBADO");
            }
        }

        // Resumen general
        Console.WriteLine("\n====================================");
        Console.WriteLine("          RESUMEN GENERAL");
        Console.WriteLine("====================================");

        Console.WriteLine("Estudiantes aprobados: " + aprobados);
        Console.WriteLine("Estudiantes reprobados: " + reprobados);

        Console.WriteLine("\nFin del programa.");
    }
}
