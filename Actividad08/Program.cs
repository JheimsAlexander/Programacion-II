/*
 * ACTIVIDAD 8: SIMULADOR DE DESCUENTOS
 * Contenidos: funciones y matrices.
 *
 * ¿Qué resuelve? Calcula, para 5 productos y 5 descuentos (5, 10, 20, 30 y 40%),
 * la ganancia unitaria, el descuento máximo sin vender bajo el costo y
 * qué productos dan pérdida en cada escenario.
 *
 * ALGORITMO
 * Entradas: arreglos de productos, costos, precios y descuentos (fijos).
 * Salidas: matriz de ganancias, descuento máximo por producto, pérdidas por escenario.
 * Funciones:
 *   PrecioConDescuento(precio, desc) = precio - precio * desc / 100
 *   GananciaUnitaria(costo, precioFinal) = precioFinal - costo
 *   DescuentoMaximo(costo, precio) = (precio - costo) / precio * 100
 * 1. Para cada producto i y cada descuento j:
 *      ganancias[i,j] = GananciaUnitaria(costos[i], PrecioConDescuento(precios[i], descuentos[j]))
 * 2. Mostrar la matriz.
 * 3. Mostrar el descuento máximo de cada producto.
 * 4. Para cada descuento j, recorrer los productos y mostrar los que tengan ganancias[i,j] < 0.
 *
 * PRUEBAS
 *  - Poleras con 40% -> precio Bs 24, pérdida de Bs 1.
 *  - Gorras con 40% -> precio 15, ganancia 0 (no es pérdida).
 */

using System;

class Program
{
    static double PrecioConDescuento(double precio, double descuento)
    {
        return precio - precio * descuento / 100;
    }

    static double GananciaUnitaria(double costo, double precioFinal)
    {
        return precioFinal - costo;
    }

    static double DescuentoMaximo(double costo, double precio)
    {
        return (precio - costo) / precio * 100;
    }

    static void Main(string[] args)
    {
        string[] productos = { "Poleras", "Pantalones", "Medias", "Chamarras", "Gorras" };
        double[] costos = { 25, 60, 5, 100, 15 };
        double[] precios = { 40, 90, 10, 150, 25 };
        double[] descuentos = { 5, 10, 20, 30, 40 };
        double[,] ganancias = new double[5, 5];

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                double precioFinal = PrecioConDescuento(precios[i], descuentos[j]);
                ganancias[i, j] = GananciaUnitaria(costos[i], precioFinal);
            }
        }

        Console.WriteLine("Matriz de ganancias unitarias (Bs)");
        Console.WriteLine("Producto".PadRight(12) + "5%".PadLeft(8) + "10%".PadLeft(8) +
                          "20%".PadLeft(8) + "30%".PadLeft(8) + "40%".PadLeft(8));
        for (int i = 0; i < 5; i++)
        {
            Console.Write(productos[i].PadRight(12));
            for (int j = 0; j < 5; j++)
            {
                Console.Write(ganancias[i, j].ToString("F2").PadLeft(8));
            }
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("Descuento máximo sin vender bajo el costo:");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(productos[i] + ": " + DescuentoMaximo(costos[i], precios[i]).ToString("F2") + "%");
        }

        Console.WriteLine();
        Console.WriteLine("Productos con pérdida por escenario:");
        for (int j = 0; j < 5; j++)
        {
            Console.Write("Descuento " + descuentos[j] + "%: ");
            bool hayPerdida = false;
            for (int i = 0; i < 5; i++)
            {
                if (ganancias[i, j] < 0)
                {
                    Console.Write(productos[i] + " (Bs " + ganancias[i, j].ToString("F2") + ")  ");
                    hayPerdida = true;
                }
            }
            if (!hayPerdida)
            {
                Console.Write("ninguno");
            }
            Console.WriteLine();
        }
    }
}