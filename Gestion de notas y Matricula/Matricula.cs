using System;
using System.Collections.Generic;

public class Matricula : ICalculoNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = new List<double>();
    }

    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (double nota in NotasParciales)
        {
            suma += nota;
        }
        return suma;
    }

    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return n1 + n2 + n3;
    }

    public void ValidarNotas(double n1, double n2, double n3)
    {
        if ((n1 + n2) > 60)
            throw new ArgumentException("La suma de n1 y n2 no puede ser mayor a 60.");
        if (n3 > 40)
            throw new ArgumentException("La nota n3 no puede ser mayor a 40.");
    }

    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal >= 0 && notaFinal <= 59)
            return "Reprobado";
        else if (notaFinal >= 60 && notaFinal <= 79)
            return "Bueno";
        else if (notaFinal >= 80 && notaFinal <= 89)
            return "Muy Bueno";
        else if (notaFinal >= 90 && notaFinal <= 100)
            return "Sobresaliente";
        else
            return "Nota fuera de rango";
    }
}
