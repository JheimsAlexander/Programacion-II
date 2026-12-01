/*
 * ACTIVIDAD 5: BÚSQUEDA DE PRODUCTOS
 * Contenidos: arreglos paralelos y funciones.
 *
 * ¿Qué resuelve?
 * Guarda los datos de 5 productos en cuatro arreglos paralelos (misma posición
 * = mismo producto), busca un código con búsqueda secuencial y muestra los
 * datos con el valor potencial de venta del stock.
 *
 * ALGORITMO (pseudocódigo)
 * Entradas: código a buscar (texto).
 * Salidas: posición del código (o -1), datos del producto, valor potencial.
 *
 * 1. Crear los arreglos codigos, productos, precios y stock con los 5 productos.
 * 2. Mostrar todos los productos:
 *      Para cada posición i, de 0 hasta el último:
 *          valor = precios[i] * stock[i]
 *          total = total + valor
 *          escribir código, producto, precio, stock y valor
 *    Escribir el total del stock.
 * 3. Pedir al usuario el código a buscar.
 * 4. Llamar a BuscarCodigo(codigos, codigo):
 *      Para cada posición i:
 *          Si codigos[i] es igual al buscado, devolver i
 *      Si termina el recorrido sin encontrarlo, devolver -1
 * 5. Si la posición es -1, escribir "no existe".
 *    Si no, escribir los datos de esa posición y su valor potencial
 *    (precios[pos] * stock[pos]).
 *
 * PRUEBAS
 *  - Entrada P003 -> posición 2, Medias, precio 10, stock 30, valor Bs 300.
 *  - Entrada P009 -> posición -1 (no existe).
 */

using System;

class Program
{
    // Búsqueda secuencial: devuelve la posición o -1 si no existe
    static int BuscarCodigo(string[] codigos, string buscado)
    {
        for (int i = 0; i < codigos.Length; i++)
        {
            if (codigos[i] == buscado)
            {
                return i;
            }
        }
        return -1;
    }

    static void Main()
    {
        // Arreglos paralelos: la posición 0 de todos es P001, la 1 es P002, etc.
        string[] codigos = { "P001", "P002", "P003", "P004", "P005" };
        string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] precios = { 40, 90, 10, 150, 25 };
        int[] stock = { 20, 10, 30, 5, 15 };

        // Paso 2: mostrar datos y valor potencial
        double total = 0;
        for (int i = 0; i < codigos.Length; i++)
        {
            double valor = precios[i] * stock[i];
            total += valor;
            Console.WriteLine(codigos[i] + " | " + productos[i] + " | Bs " + precios[i] +
                              " | Stock " + stock[i] + " | Valor Bs " + valor);
        }
        Console.WriteLine("Valor potencial total del stock: Bs " + total);

        // Pasos 3 a 5: buscar
        Console.Write("Ingrese el código a buscar: ");
        string codigo = Console.ReadLine();
        int pos = BuscarCodigo(codigos, codigo);

        if (pos == -1)
        {
            Console.WriteLine("Posición: -1 (no existe)");
        }
        else
        {
            Console.WriteLine("Posición: " + pos);
            Console.WriteLine(codigos[pos] + ": " + productos[pos] + ", precio " + precios[pos] +  ", stock " + stock[pos] + ", valor potencial Bs " + (precios[pos] * stock[pos]));
        }
    }
}