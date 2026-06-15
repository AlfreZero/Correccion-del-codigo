using System;

class Program
{
    static void Main()
    {
        // Arreglos base para los productos/eventos
        string[] catalogo = { "A", "B", "C", "D", "E" };
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };

        // Matriz de registros: 50 filas y 3 columnas
        int[,] registros = new int[50, 3];
        int contador = 0;

        int opcion = 0;
        do
        {
            Console.WriteLine("\n1. Registrar evento");
            Console.WriteLine("2. Mostrar registros");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            // Validación para evitar que el programa se caiga si digitan letras
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        // Se usa 'ref' para que el método modifique el contador original del Main
                        RegistrarEvento(registros, catalogo, precios, ref contador);
                        break;
                    case 2:
                        MostrarRegistros(registros, catalogo, contador);
                        break;
                    case 3:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número válido.");
            }

        } while (opcion != 3);
    }

    // Se cambió a 'ref int contador' para que conserve el avance de las filas en el Main
    static void RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, ref int contador)
    {
        // Validación de seguridad para no pasarse del tamaño de la matriz
        if (contador >= matriz.GetLength(0))
        {
            Console.WriteLine("Error: Se alcanzó el límite máximo de registros (50).");
            return;
        }

        string codigo;
        Console.Write("Ingrese código (ej: A, B, C...): ");
        codigo = Console.ReadLine();

        int pos = -1;

        // CORRECCIÓN: Se cambió '<=' por '<' para evitar el error IndexOutOfRangeException
        for (int i = 0; i < catalogo.Length; i++)
        {
            if (catalogo[i] == codigo)
            {
                pos = i;
                break; // Rompe el ciclo al encontrarlo para mejorar rendimiento
            }
        }

        if (pos == -1)
        {
            Console.WriteLine("Código no encontrado");
        }
        else
        {
            Console.Write("Cantidad: ");
            double cantidad = Convert.ToDouble(Console.ReadLine());

            // Asignación de datos en las columnas correspondientes
            matriz[contador, 0] = pos;
            matriz[contador, 1] = (int)cantidad;
            matriz[contador, 2] = 1;

            // Incrementa el contador real en el Main gracias al parámetro 'ref'
            contador++;
            Console.WriteLine("¡Evento registrado con éxito!");
        }
    }

    static void MostrarRegistros(int[,] matriz, string[] catalogo, int contador)
    {
        if (contador == 0)
        {
            Console.WriteLine("No hay registros almacenados actualmente.");
            return;
        }

        Console.WriteLine("\n--- REGISTROS ACTUALES ---");
        for (int i = 0; i < contador; i++)
        {
            int indiceCatalogo = matriz[i, 0];
            Console.WriteLine($"Registro #{i + 1} -> Ítem: " + catalogo[indiceCatalogo] + $" | Cantidad: {matriz[i, 1]}");
        }
    }
}