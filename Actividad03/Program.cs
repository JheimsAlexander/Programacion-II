/*
 * ACTIVIDAD 3: REGISTRO DIARIO DE VENTAS
 * Contenidos: ciclos, contadores y acumuladores (sin arreglos).
 *
 * ¿Qué resuelve? Lee ventas hasta ingresar 0 y calcula cantidad, total,
 * promedio, mayor y menor.
 *
 * ALGORITMO
 * Entradas: importes de venta (el 0 termina; los negativos se rechazan).
 * Salidas: cantidad, total, promedio, mayor, menor.
 * 1. cantidad = 0, total = 0, mayor = 0, menor = 0.
 * 2. Repetir:
 *      a. Leer venta.
 *      b. Si venta < 0, avisar y volver a pedir.
 *      c. Si venta == 0, salir del ciclo.
 *      d. cantidad = cantidad + 1; total = total + venta.
 *      e. Si es la primera venta, mayor = menor = venta.
 *         Si no, actualizar mayor y menor comparando.
 * 3. Si cantidad == 0, mostrar "No existen ventas".
 *    Si no, promedio = total / cantidad y mostrar todo.
 *
 * PRUEBAS
 *  - 50, 120, 80, 200, 0 -> 4 ventas, total 450, promedio 112,5, mayor 200, menor 50.
 *  - Solo 0 -> "No existen ventas".
 */

using System;

class Program
{
    static void Main()
    {
        int cantidad = 0;
        double total = 0;
        double mayor = 0;
        double menor = 0;

        while (true)
        {
            Console.Write("Importe de venta (0 para terminar): ");
            double venta = double.Parse(Console.ReadLine());

            if (venta < 0)
            {
                Console.WriteLine("Venta no válida, ingrese de nuevo");
                continue;
            }

            if (venta == 0)
            {
                break;
            }

            cantidad = cantidad + 1;
            total = total + venta;

            if (cantidad == 1)
            {
                mayor = venta;
                menor = venta;
            }
            else
            {
                if (venta > mayor)
                {
                    mayor = venta;
                }
                if (venta < menor)
                {
                    menor = venta;
                }
            }
        }

        if (cantidad == 0)
        {
            Console.WriteLine("No existen ventas");
        }
        else
        {
            double promedio = total / cantidad;
            Console.WriteLine("Cantidad de ventas: " + cantidad);
            Console.WriteLine("Total: " + total);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Mayor: " + mayor);
            Console.WriteLine("Menor: " + menor);
        }
    }
}