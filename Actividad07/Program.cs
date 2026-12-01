/*
 * ACTIVIDAD 7: MATRIZ DE VENTAS
 * Contenidos: arreglos bidimensionales.
 *
 * ¿Qué resuelve? Con una matriz de 4 productos x 5 días calcula totales por
 * producto, por día, el producto más vendido, el mejor día y el total general.
 *
 * ALGORITMO
 * Entradas: matriz ventas[4,5], nombres de productos y de días.
 * Salidas: totales, producto más vendido, día de mayor venta, total general.
 * 1. Crear totalProducto[4], totalDia[5] y totalGeneral = 0.
 * 2. Para cada fila f y cada columna c:
 *      totalProducto[f] += ventas[f,c]; totalDia[c] += ventas[f,c];
 *      totalGeneral += ventas[f,c]
 * 3. Buscar la posición del mayor en totalProducto y en totalDia.
 * 4. Mostrar los resultados.
 *
 * PRUEBAS
 *  - Datos del enunciado -> 26, 15, 54, 20; viernes 32; total 115.
 *  - Poner todo en 0 -> totales 0.
 */

using System;

class Program
{
    static void Main()
    {
        string[] nombres = { "Poleras", "Pantalones", "Medias", "Gorras" };
        string[] dias = { "Lun", "Mar", "Mié", "Jue", "Vie" };
        int[,] ventas =
        {
            { 5, 3, 8, 4, 6 },
            { 2, 4, 1, 3, 5 },
            { 10, 8, 12, 9, 15 },
            { 3, 2, 5, 4, 6 }
        };

        int[] totalProducto = new int[4];
        int[] totalDia = new int[5];
        int totalGeneral = 0;

        for (int f = 0; f < 4; f++)
        {
            for (int c = 0; c < 5; c++)
            {
                totalProducto[f] += ventas[f, c];
                totalDia[c] += ventas[f, c];
                totalGeneral += ventas[f, c];
            }
        }

        int mejorProducto = 0;
        for (int f = 1; f < 4; f++)
        {
            if (totalProducto[f] > totalProducto[mejorProducto])
            {
                mejorProducto = f;
            }
        }

        int mejorDia = 0;
        for (int c = 1; c < 5; c++)
        {
            if (totalDia[c] > totalDia[mejorDia])
            {
                mejorDia = c;
            }
        }

        for (int f = 0; f < 4; f++)
        {
            Console.WriteLine("Total " + nombres[f] + ": " + totalProducto[f]);
        }
        for (int c = 0; c < 5; c++)
        {
            Console.WriteLine("Total " + dias[c] + ": " + totalDia[c]);
        }
        Console.WriteLine("Producto más vendido: " + nombres[mejorProducto]);
        Console.WriteLine("Día de mayor venta: " + dias[mejorDia]);
        Console.WriteLine("Total general: " + totalGeneral);
    }
}