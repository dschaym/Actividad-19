double precio;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese el precio:");
    correcto = double.TryParse(Console.ReadLine(), out precio);
    if (correcto)
    {
        if (precio <= 0)
        {
            correcto = false;
            Console.WriteLine("Precio inválido");
        }
    }
    Console.ReadKey();
} while (!correcto);
Console.Clear();
Console.WriteLine($"Precio válido: Q{precio}");
Console.ReadKey();