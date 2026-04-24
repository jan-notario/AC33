using System;
using System.Collections.Generic;
using System.Linq; // Necesario para usar LINQ

public class Empleado
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Departamento { get; set; }

    public Empleado(string nombre, int edad, string departamento)
    {
        Nombre = nombre;
        Edad = edad;
        Departamento = departamento;
    }
}

class Program
{
    static void Main()
    {
        List<Empleado> empleados = new List<Empleado>
        {
            new Empleado("Laura", 28, "Marketing"),
            new Empleado("Carlos", 35, "Ventas"),
            new Empleado("Sofía", 23, "Marketing"),
            new Empleado("Javier", 42, "Finanzas"),
            new Empleado("Marta", 31, "Ventas")
        };

        // Obtener empleados menores de 20 años
        var empleadosJovenes = (from empleado in empleados
                                where empleado.Edad < 20
                                select empleado).ToList();
        Console.WriteLine("Empleados menores de 20 años:");
        foreach (var emp in empleadosJovenes)
        {
            Console.WriteLine($"- {emp.Nombre} ({emp.Edad} años) - {emp.Departamento}");
        }

        // Haz una media de edad de todos los empleados
        var edadMedia = (from empleado in empleados
                         select empleado.Edad).Average();
        Console.WriteLine($"Edad media de los empleados: {edadMedia} años");

        // Ordena la lista de empleados por departamento en orden ascendente
        var empleadosOrdenados = (from empleado in empleados
                                  orderby empleado.Departamento
                                  select empleado).ToList();
        Console.WriteLine("Empleados ordenados por departamento:");
        foreach (var emp in empleadosOrdenados)
        {
            Console.WriteLine($"- {emp.Nombre} ({emp.Edad} años) - {emp.Departamento}");
        }

        // Selecciona el empleado de mayor edad
        var empleadoMayorEdad = (from empleado in empleados
                                 orderby empleado.Edad descending
                                 select empleado).FirstOrDefault();

        Console.WriteLine($"Empleado de mayor edad: {empleadoMayorEdad.Nombre} ({empleadoMayorEdad.Edad} años) - {empleadoMayorEdad.Departamento}");

        // Selecciona el primer empleado que tenga más de 30 años
        var empleadoMayor30 = (from empleado in empleados
                               where empleado.Edad > 30
                               select empleado).FirstOrDefault();

        Console.WriteLine($"Primer empleado con más de 30 años: {empleadoMayor30.Nombre} ({empleadoMayor30.Edad} años) - {empleadoMayor30.Departamento}");

        // Selecciona los 2 primeros empleados
        var primerosEmpleados = (from empleado in empleados
                                 orderby empleado.Nombre
                                 select empleado).Take(2).ToList();

        Console.WriteLine("Primeros 2 empleados:");
        foreach (var emp in primerosEmpleados)
        {
            Console.WriteLine($"- {emp.Nombre} ({emp.Edad} años) - {emp.Departamento}");
        }

    }
}