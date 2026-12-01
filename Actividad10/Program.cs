/*
 * ACTIVIDAD 10: OPTIMIZACIÓN DE UN PRESUPUESTO COMERCIAL
 * Contenidos: ciclos anidados y búsqueda exhaustiva.
 *
 * ¿Qué resuelve? Con un presupuesto dado, busca cuántas poleras (mínimo 2) y
 * cuántos pares de medias (mínimo 5) comprar para obtener la mayor ganancia.
 *
 * ALGORITMO
 * Entradas: presupuesto en Bs.
 * Salidas: cantidades, inversión, saldo y ganancia de la mejor combinación.
 * Datos: polera costo 25, precio 40; medias costo 5, precio 10.
 * 1. Leer el presupuesto.
 * 2. maxPoleras = presupuesto / 25 y maxMedias = presupuesto / 5 (enteros).
 * 3. Para p desde 2 hasta maxPoleras:
 *      Para m desde 5 hasta maxMedias:
 *          inversión = p * 25 + m * 5
 *          Si inversión <= presupuesto:
 *              ganancia = p * 15 + m * 5
 *              Si es la primera combinación válida o ganancia > mejorGanancia,
 *              guardar p, m, inversión y ganancia.
 * 4. Si no hubo ninguna combinación válida, mostrar "Presupuesto insuficiente".
 *    Si no, mostrar la mejor combinación y el saldo = presupuesto - inversión.
 *
 * PRUEBAS
 *  - Presupuesto 300 -> 2 poleras y 50 medias, inversión 300, saldo 0, ganancia 280.
 *  - Presupuesto 50 -> presupuesto insuficiente (el mínimo es Bs 75).
 */

using System;

class Program
{
    static void Main()
    {
        double costoPolera = 25;
        double precioPolera = 40;
        double costoMedias = 5;
        double precioMedias = 10;

        Console.Write("Presupuesto en Bs: ");
        double presupuesto = double.Parse(Console.ReadLine());

        int maxPoleras = (int)(presupuesto / costoPolera);
        int maxMedias = (int)(presupuesto / costoMedias);

        bool hayCombinacion = false;
        int mejorPoleras = 0;
        int mejorMedias = 0;
        double mejorInversion = 0;
        double mejorGanancia = 0;

        for (int p = 2; p <= maxPoleras; p++)
        {
            for (int m = 5; m <= maxMedias; m++)
            {
                double inversion = p * costoPolera + m * costoMedias;
                if (inversion <= presupuesto)
                {
                    double ganancia = p * (precioPolera - costoPolera) + m * (precioMedias - costoMedias);
                    if (!hayCombinacion || ganancia > mejorGanancia)
                    {
                        hayCombinacion = true;
                        mejorPoleras = p;
                        mejorMedias = m;
                        mejorInversion = inversion;
                        mejorGanancia = ganancia;
                    }
                }
            }
        }

        if (!hayCombinacion)
        {
            Console.WriteLine("Presupuesto insuficiente. Se necesitan al menos Bs 75");
        }
        else
        {
            Console.WriteLine("Poleras: " + mejorPoleras);
            Console.WriteLine("Pares de medias: " + mejorMedias);
            Console.WriteLine("Inversión: Bs " + mejorInversion);
            Console.WriteLine("Saldo: Bs " + (presupuesto - mejorInversion));
            Console.WriteLine("Ganancia potencial: Bs " + mejorGanancia);
        }
    }
}