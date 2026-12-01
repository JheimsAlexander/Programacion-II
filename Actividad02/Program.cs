/*
 * ACTIVIDAD 2: CLASIFICACIÓN DE PRODUCTOS
 * Contenidos: estructuras de decisión.
 *
 * ¿Qué resuelve? Calcula la rentabilidad sobre el costo y clasifica el producto.
 *
 * ALGORITMO
 * Entradas: nombre, costo (>0), precio (>=0).
 * Salidas: rentabilidad (%) y clasificación.
 * 1. Pedir los datos.
 * 2. Si costo <= 0 o precio < 0, mostrar error y terminar.
 * 3. rentabilidad = (precio - costo) / costo * 100
 * 4. Si rentabilidad < 0 -> Pérdida
 *    Si no, si rentabilidad < 15 -> Baja
 *    Si no, si rentabilidad < 30 -> Media
 *    Si no -> Alta
 * 5. Mostrar rentabilidad y clasificación.
 *
 * PRUEBAS
 *  - Costo 60, precio 90 -> 50%, Alta.
 *  - Costo 0 -> mensaje de error.
 */

using System;

class Program
{
    static void Main()
    {
        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();
        Console.Write("Costo unitario Bs: ");
        double costo = double.Parse(Console.ReadLine());
        Console.Write("Precio de venta Bs: ");
        double precio = double.Parse(Console.ReadLine());

        if (costo <= 0 || precio < 0)
        {
            Console.WriteLine("Error: el costo debe ser mayor a 0 y el precio no puede ser negativo");
        }
        else
        {
            double rentabilidad = (precio - costo) / costo * 100;
            string clasificacion;

            if (rentabilidad < 0)
            {
                clasificacion = "Pérdida";
            }
            else if (rentabilidad < 15)
            {
                clasificacion = "Baja";
            }
            else if (rentabilidad < 30)
            {
                clasificacion = "Media";
            }
            else
            {
                clasificacion = "Alta";
            }

            Console.WriteLine("Rentabilidad: " + rentabilidad + "%");
            Console.WriteLine("Clasificación: " + clasificacion);
        }
    }
}