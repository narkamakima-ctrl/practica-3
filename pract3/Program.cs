using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    class Estudiante
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public double Nota1, Nota2, Nota3, Nota4;
        public double Promedio => (Nota1 + Nota2 + Nota3 + Nota4) / 4;
        public string Literal
        {
            get
            {
                double p = Promedio;
                if (p > 90 && p <= 100) return "A";
                if (p > 80) return "B";
                if (p > 70) return "C";
                return "D";
            }
        }
    }

    static void Main()
    {
        List<Estudiante> listaEstudiantes = new List<Estudiante>();
        string continuar;

        do
        {
            Console.Write("Ingrese Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;
            Console.Write("Ingrese Apellido: ");
            string apellido = Console.ReadLine() ?? string.Empty;
            Estudiante est = new Estudiante
            {
                Nombre = nombre,
                Apellido = apellido
            };
            Console.Write("Ingrese 4 notas separadas por espacio: ");
            string inputNotas = Console.ReadLine() ?? string.Empty;
            string[] notas = inputNotas.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (notas.Length < 4)
            {
                // Rellenar con ceros si faltan notas
                Array.Resize(ref notas, 4);
                for (int i = 0; i < 4; i++)
                    notas[i] = notas[i] ?? "0";
            }

            // Parseo seguro de notas
            est.Nota1 = double.TryParse(notas[0], out double n1) ? n1 : 0.0;
            est.Nota2 = double.TryParse(notas[1], out double n2) ? n2 : 0.0;
            est.Nota3 = double.TryParse(notas[2], out double n3) ? n3 : 0.0;
            est.Nota4 = double.TryParse(notas[3], out double n4) ? n4 : 0.0;

            listaEstudiantes.Add(est);

            Console.Write("¿Desea ingresar otro estudiante? (s/n): ");
            continuar = Console.ReadLine()?.ToLower() ?? "n";
        } while (continuar == "s");

        // Ordenar por Apellido
        var listaOrdenada = listaEstudiantes.OrderBy(e => e.Apellido).ToList();

        // Mostrar reporte
        Console.WriteLine("\n--- Reporte de Calificaciones ---");
        foreach (var e in listaOrdenada)
        {
            Console.WriteLine($"{e.Nombre} {e.Apellido} | Promedio: {e.Promedio} | Literal: {e.Literal}");
        }

        // Totales
        Console.WriteLine($"\nEstudiantes en A: {listaOrdenada.Count(e => e.Literal == "A")}");
        Console.WriteLine($"Estudiantes en B: {listaOrdenada.Count(e => e.Literal == "B")}");
        Console.WriteLine($"Estudiantes en C: {listaOrdenada.Count(e => e.Literal == "C")}");
        Console.WriteLine($"Estudiantes en Reprobados (D): {listaOrdenada.Count(e => e.Literal == "D")}");
    }
}