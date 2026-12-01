/*
 * ACTIVIDAD 4: ANÁLISIS DE VENTAS SEMANALES
 * Contenidos: arreglos unidimensionales.
 *
 * ¿Qué resuelve? Con las ventas de lunes a domingo calcula total, promedio,
 * día de mayor y menor venta y los días que superan el promedio.
 *
 * ALGORITMO
 * Entradas: arreglo de 7 días y arreglo de 7 ventas.
 * Salidas: total, promedio, día mayor, día menor, días sobre el promedio.
 * 1. total = suma de todas las ventas (recorrido con for).
 * 2. promedio = total / 7.
 * 3. posMayor = 0 y posMenor = 0.
 *    Desde i = 1 hasta 6: si ventas[i] > ventas[posMayor], posMayor = i;
 *    si ventas[i] < ventas[posMenor], posMenor = i.
 * 4. Recorrer las ventas y mostrar los días con venta > promedio.
 *
 * PRUEBAS
 *  - Datos del enunciado -> total 1850, promedio 264,29, mayor sábado,
 *    menor lunes, superan: viernes, sábado y domingo.
 *  - Cambiar una venta y comprobar que el resultado cambia.
 */

using System;

class Program
{
    static void Main()
    {
        string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
        double[] ventas = { 150, 200, 180, 250, 320, 450, 300 };

        double total = 0;
        for (int i = 0; i < ventas.Length; i++)
        {
            total += ventas[i];
        }
        double promedio = total / ventas.Length;

        int posMayor = 0;
        int posMenor = 0;
        for (int i = 1; i < ventas.Length; i++)
        {
            if (ventas[i] > ventas[posMayor])
            {
                posMayor = i;
            }
            if (ventas[i] < ventas[posMenor])
            {
                posMenor = i;
            }
        }

        Console.WriteLine("Total: Bs " + total);
        Console.WriteLine("Promedio: Bs " + promedio.ToString("F2"));
        Console.WriteLine("Mayor venta: " + dias[posMayor] + " (Bs " + ventas[posMayor] + ")");
        Console.WriteLine("Menor venta: " + dias[posMenor] + " (Bs " + ventas[posMenor] + ")");

        Console.WriteLine("Superan el promedio:");
        for (int i = 0; i < ventas.Length; i++)
        {
            if (ventas[i] > promedio)
            {
                Console.WriteLine("- " + dias[i]);
            }
        }
    }
}