// See https://aka.ms/new-console-template for more information
using System;
using System.Runtime.InteropServices;
using System.Timers;

class Program
{
    static void Main(string[] args)
    {

        List<Empleado> empleados = new List<Empleado>
{
new Empleado ("Laura", 28, "Marketing"),
new Empleado ("Carlos", 35, "Ventas"),
new Empleado ("Sofía", 23, "Marketing"),
new Empleado ("Javier", 42, "Finanzas"),
new Empleado ("Marta", 31, "Ventas")
};

        // 1.Empleados menores de 20 años


        var menoresDe20 = from e in empleados
                          where e.Edad < 20
                          select e;

        foreach (var emp in menoresDe20)
        {
            Console.WriteLine(emp.Nombre);
        }




        //  2.Media de edad de todos los empleados
        var mediaEdad = (from e in empleados
                         select e.Edad).Average();

        Console.WriteLine(mediaEdad);

        // 3.Ordenar por departamento(ascendente)
        var ordenados = from e in empleados
                        orderby e.Departamento ascending
                        select e;

        foreach (var emp in ordenados)
        {
            Console.WriteLine(emp.Nombre + " - " + emp.Departamento);
        }


        // 4.Empleado de mayor edad
        var mayor = (from e in empleados
                     orderby e.Edad descending
                     select e).First();

        Console.WriteLine(mayor.Nombre);


        // 5.Primer empleado con más de 30 años


        var primeroMayor30 = (from e in empleados
                              where e.Edad > 30
                              select e).First();

        Console.WriteLine(primeroMayor30.Nombre);

        // 6.Los 2 primeros empleados

        var dosPrimeros = (from e in empleados
                           select e).Take(2);

        foreach (var emp in dosPrimeros)
        {
            Console.WriteLine(emp.Nombre);
        

        }




    }
    public class Empleado
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Departamento { get; set; }
        public Empleado(string nombre, int edad, string
        departamento)
        {
            Nombre = nombre;
            Edad = edad;
            Departamento = departamento;
        }
    }








}











