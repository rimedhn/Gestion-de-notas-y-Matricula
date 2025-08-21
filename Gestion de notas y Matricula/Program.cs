
using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        // Inicialización de datos
        Alumno alumno = new Alumno(
            nombre: "RICARDO A. MEDINA",
            numeroCuenta: "T32341240",
            email: "ricardomedina@unitec.edu"
        );

        Asignatura asignatura = new Asignatura(
            nombreAsignatura: "Programación II",
            nombreDocente: "Roger Iván Gurdián Castillo",
            horario: "Lunes y Miércoles 18:00-19:30"
        );

        Matricula matricula = new Matricula(alumno, asignatura);

        double n1 = 0, n2 = 0, n3 = 0;

        try
        {
            Console.Write("Ingrese la nota del primer parcial (máx 30): ");
            n1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Ingrese la nota del segundo parcial (máx 30): ");
            n2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Ingrese la nota del tercer parcial (máx 40): ");
            n3 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            // Validación
            matricula.ValidarNotas(n1, n2, n3);

            // Almacenar notas
            matricula.NotasParciales.Add(n1);
            matricula.NotasParciales.Add(n2);
            matricula.NotasParciales.Add(n3);

            // Calcular nota final - interfaz
            double notaFinalInterfaz = matricula.CalcularNotaFinal();
            string mensajeInterfaz = matricula.ObtenerMensajeNota(notaFinalInterfaz);

            Console.WriteLine($"\nCálculo por interfaz:");
            Console.WriteLine($"Nota final: {notaFinalInterfaz}");
            Console.WriteLine($"Mensaje: {mensajeInterfaz}");

            // Calcular nota final - sobrecarga
            double notaFinalSobrecarga = matricula.CalcularNotaFinal(n1, n2, n3);
            string mensajeSobrecarga = matricula.ObtenerMensajeNota(notaFinalSobrecarga);

            Console.WriteLine($"\nCálculo por método sobrecargado:");
            Console.WriteLine($"Nota final: {notaFinalSobrecarga}");
            Console.WriteLine($"Mensaje: {mensajeSobrecarga}");

        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debe ingresar un valor numérico para la nota.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error de validación: {ex.Message}");
        }
    }
}