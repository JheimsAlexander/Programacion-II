/*
 * ACTIVIDAD 1: CÁLCULO DE GANANCIAS
 * Contenidos: variables y operadores aritméticos.
 *
 * ¿Qué resuelve? Calcula inversión, ingreso, ganancia y rentabilidad de un producto.
 *
 * ALGORITMO
 * Entradas: nombre, cantidad (>0), costo unitario (>0), precio de venta (>=0).
 * Salidas: inversión, ingreso, ganancia y rentabilidad (%).
 * 1. Pedir los 4 datos.
 * 2. Si cantidad <= 0 o costo <= 0 o precio < 0, mostrar error y terminar.
 * 3. inversión = cantidad * costo
 * 4. ingreso = cantidad * precio
 * 5. ganancia = ingreso - inversión
 * 6. rentabilidad = ganancia / inversión * 100
 * 7. Mostrar los resultados.
 *
 * PRUEBAS
 *  - 20 poleras, costo 25, precio 40 -> 500, 800, 300, 60%.
 *  - cantidad 0 -> mensaje de error.
 */

using System;

class Program
{
    static void Main()
    {
        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();
        Console.Write("Cantidad adquirida: ");
        int cantidad = int.Parse(Console.ReadLine());
        Console.Write("Costo unitario Bs: ");
        double costo = double.Parse(Console.ReadLine());
        Console.Write("Precio de venta Bs: ");
        double precio = double.Parse(Console.ReadLine());

        if (cantidad <= 0 || costo <= 0 || precio < 0)
        {
            Console.WriteLine("Error: la cantidad y el costo deben ser mayores a cero y el precio no puede ser negativo");
        }
        else
        {
            double inversion = cantidad * costo;
            double ingreso = cantidad * precio;
            double ganancia = ingreso - inversion;
            double rentabilidad = ganancia / inversion * 100;

            Console.WriteLine("Inversión: " + inversion);
            Console.WriteLine("Ingreso: " + ingreso);
            Console.WriteLine("Ganancia: " + ganancia);
            Console.WriteLine("Rentabilidad: " + rentabilidad + "%");
        }
    }
}