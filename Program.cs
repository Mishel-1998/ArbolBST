using System;

class Program
{
    static void Main()
    {
        ArbolBST arbol = new ArbolBST();
        int opcion = -1;

        do
        {
            Console.WriteLine("\n--- MENÚ BST ---");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorridos");
            Console.WriteLine("5. Min, Max, Altura");
            Console.WriteLine("6. Limpiar");
            Console.WriteLine("0. Salir");

            Console.Write("Opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese un número válido");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Valor: ");
                    if (int.TryParse(Console.ReadLine(), out int valInsert))
                        arbol.Insertar(valInsert);
                    else
                        Console.WriteLine("Entrada inválida");
                    break;

                case 2:
                    Console.Write("Buscar: ");
                    if (int.TryParse(Console.ReadLine(), out int valBuscar))
                        Console.WriteLine(arbol.Buscar(valBuscar) ? "Existe" : "No existe");
                    else
                        Console.WriteLine("Entrada inválida");
                    break;

                case 3:
                    Console.Write("Eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out int valEliminar))
                        arbol.Raiz = arbol.Eliminar(arbol.Raiz, valEliminar);
                    else
                        Console.WriteLine("Entrada inválida");
                    break;

                case 4:
                    if (arbol.Raiz == null)
                    {
                        Console.WriteLine("El árbol está vacío");
                    }
                    else
                    {
                        Console.WriteLine("Inorden:");
                        arbol.Inorden(arbol.Raiz);

                        Console.WriteLine("\nPreorden:");
                        arbol.Preorden(arbol.Raiz);

                        Console.WriteLine("\nPostorden:");
                        arbol.Postorden(arbol.Raiz);
                    }
                    break;

                case 5:
                    if (arbol.Raiz != null)
                    {
                        Console.WriteLine("Min: " + arbol.Minimo(arbol.Raiz));
                        Console.WriteLine("Max: " + arbol.Maximo(arbol.Raiz));
                        Console.WriteLine("Altura: " + arbol.Altura(arbol.Raiz));
                    }
                    else
                    {
                        Console.WriteLine("El árbol está vacío");
                    }
                    break;

                case 6:
                    arbol.Limpiar();
                    break;

                case 0:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

        } while (opcion != 0);
    }
}