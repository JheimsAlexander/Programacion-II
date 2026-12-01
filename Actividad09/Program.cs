/*
 * ACTIVIDAD 9: GESTIÓN DE INVENTARIO EN MEMORIA
 * Contenidos: listas dinámicas, funciones y CRUD.
 *
 * ¿Qué resuelve? Un menú repetitivo para registrar, listar, buscar, modificar
 * y eliminar productos, ver stock bajo (< 5) y el valor del inventario al costo.
 *
 * ALGORITMO
 * Datos: 5 listas paralelas (código, nombre, stock, costo, precio).
 * 1. Repetir hasta que la opción sea 8:
 *      Mostrar el menú, leer la opción y llamar a su función.
 * 2. Registrar: pedir código; si ya existe, error. Pedir los demás datos;
 *    si stock, costo o precio son negativos, error. Si todo es válido, agregar a las 5 listas.
 * 3. Listar: recorrer las listas y mostrar cada producto.
 * 4. Buscar: pedir código y usar BuscarPosicion (devuelve la posición o -1).
 * 5. Modificar: si el código existe, pedir los nuevos datos, validarlos y reemplazarlos.
 * 6. Eliminar: si el código existe, quitar esa posición de las 5 listas.
 * 7. Stock bajo: mostrar los productos con stock < 5.
 * 8. Valor del inventario: sumar costo * stock de todos los productos.
 *
 * PRUEBAS
 *  - Registrar P001, Poleras, stock 4, costo 25, precio 40 -> aparece en stock bajo
 *    y el valor del inventario es Bs 100.
 *  - Registrar P001 otra vez -> error de código repetido.
 */

using System;
using System.Collections.Generic;

class Program
{
    static List<string> codigos = new List<string>();
    static List<string> nombres = new List<string>();
    static List<int> stocks = new List<int>();
    static List<double> costos = new List<double>();
    static List<double> precios = new List<double>();

    static int BuscarPosicion(string codigo)
    {
        for (int i = 0; i < codigos.Count; i++)
        {
            if (codigos[i] == codigo)
            {
                return i;
            }
        }
        return -1;
    }

    static void MostrarProducto(int i)
    {
        Console.WriteLine(codigos[i] + " | " + nombres[i] + " | Stock " + stocks[i] +
                          " | Costo Bs " + costos[i] + " | Precio Bs " + precios[i]);
    }

    static void RegistrarProducto()
    {
        Console.Write("Código: ");
        string codigo = Console.ReadLine();
        if (BuscarPosicion(codigo) != -1)
        {
            Console.WriteLine("Error: el código ya existe");
            return;
        }
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Stock: ");
        int stock = int.Parse(Console.ReadLine());
        Console.Write("Costo unitario: ");
        double costo = double.Parse(Console.ReadLine());
        Console.Write("Precio de venta: ");
        double precio = double.Parse(Console.ReadLine());

        if (stock < 0 || costo < 0 || precio < 0)
        {
            Console.WriteLine("Error: no se permiten valores negativos");
            return;
        }

        codigos.Add(codigo);
        nombres.Add(nombre);
        stocks.Add(stock);
        costos.Add(costo);
        precios.Add(precio);
        Console.WriteLine("Producto registrado");
    }

    static void ListarProductos()
    {
        if (codigos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados");
            return;
        }
        for (int i = 0; i < codigos.Count; i++)
        {
            MostrarProducto(i);
        }
    }

    static void BuscarProducto()
    {
        Console.Write("Código a buscar: ");
        string codigo = Console.ReadLine();
        int pos = BuscarPosicion(codigo);
        if (pos == -1)
        {
            Console.WriteLine("El producto no existe");
        }
        else
        {
            MostrarProducto(pos);
        }
    }

    static void ModificarProducto()
    {
        Console.Write("Código a modificar: ");
        string codigo = Console.ReadLine();
        int pos = BuscarPosicion(codigo);
        if (pos == -1)
        {
            Console.WriteLine("El producto no existe");
            return;
        }
        Console.Write("Nuevo nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Nuevo stock: ");
        int stock = int.Parse(Console.ReadLine());
        Console.Write("Nuevo costo: ");
        double costo = double.Parse(Console.ReadLine());
        Console.Write("Nuevo precio: ");
        double precio = double.Parse(Console.ReadLine());

        if (stock < 0 || costo < 0 || precio < 0)
        {
            Console.WriteLine("Error: no se permiten valores negativos");
            return;
        }

        nombres[pos] = nombre;
        stocks[pos] = stock;
        costos[pos] = costo;
        precios[pos] = precio;
        Console.WriteLine("Producto modificado");
    }

    static void EliminarProducto()
    {
        Console.Write("Código a eliminar: ");
        string codigo = Console.ReadLine();
        int pos = BuscarPosicion(codigo);
        if (pos == -1)
        {
            Console.WriteLine("El producto no existe");
            return;
        }
        codigos.RemoveAt(pos);
        nombres.RemoveAt(pos);
        stocks.RemoveAt(pos);
        costos.RemoveAt(pos);
        precios.RemoveAt(pos);
        Console.WriteLine("Producto eliminado");
    }

    static void MostrarStockBajo()
    {
        bool hay = false;
        for (int i = 0; i < codigos.Count; i++)
        {
            if (stocks[i] < 5)
            {
                MostrarProducto(i);
                hay = true;
            }
        }
        if (!hay)
        {
            Console.WriteLine("No hay productos con stock bajo");
        }
    }

    static void MostrarValorInventario()
    {
        double total = 0;
        for (int i = 0; i < codigos.Count; i++)
        {
            total += costos[i] * stocks[i];
        }
        Console.WriteLine("Valor del inventario (al costo): Bs " + total);
    }

    static void Main()
    {
        int opcion = 0;
        while (opcion != 8)
        {
            Console.WriteLine();
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar productos");
            Console.WriteLine("3. Buscar producto");
            Console.WriteLine("4. Modificar producto");
            Console.WriteLine("5. Eliminar producto");
            Console.WriteLine("6. Mostrar productos con stock bajo");
            Console.WriteLine("7. Mostrar valor del inventario");
            Console.WriteLine("8. Salir");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1) RegistrarProducto();
            else if (opcion == 2) ListarProductos();
            else if (opcion == 3) BuscarProducto();
            else if (opcion == 4) ModificarProducto();
            else if (opcion == 5) EliminarProducto();
            else if (opcion == 6) MostrarStockBajo();
            else if (opcion == 7) MostrarValorInventario();
            else if (opcion == 8) Console.WriteLine("Hasta pronto");
            else Console.WriteLine("Opción no válida");
        }
    }
}