/*
 * ACTIVIDAD 6: ORDENAMIENTO DE PRODUCTOS
 * Contenidos: ciclos anidados e intercambio.
 *
 * ¿Qué resuelve? Ordena los productos de menor a mayor precio con el método
 * burbuja, manteniendo la correspondencia entre los 4 arreglos.
 *
 * ALGORITMO
 * Entradas: arreglos codigos, productos, precios, stock.
 * Salidas: los mismos arreglos ordenados por precio.
 * 1. Para i desde 0 hasta n-2:
 *      Para j desde 0 hasta n-2-i:
 *          Si precios[j] > precios[j+1], intercambiar la posición j y j+1
 *          en LOS CUATRO arreglos.
 * 2. Mostrar los productos.
 *
 * PRUEBAS
 *  - Datos de la actividad 5 -> P003, P005, P001, P002, P004.
 *  - Con los datos ya ordenados no debe cambiar nada.
 */

using System;

class Program
{
    static void Main()
    {
        string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
        string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] precios = { 40, 90, 10, 150, 25 };
        int[] stock = { 20, 10, 30, 5, 15 };

        int n = precios.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (precios[j] > precios[j + 1])
                {
                    double auxPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = auxPrecio;

                    string auxCodigo = codigos[j];
                    codigos[j] = codigos[j + 1];
                    codigos[j + 1] = auxCodigo;

                    string auxProducto = productos[j];
                    productos[j] = productos[j + 1];
                    productos[j + 1] = auxProducto;

                    int auxStock = stock[j];
                    stock[j] = stock[j + 1];
                    stock[j + 1] = auxStock;
                }
            }
        }

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(codigos[i] + " | " + productos[i] + " | Bs " + precios[i] + " | Stock " + stock[i]);
        }
    }
}