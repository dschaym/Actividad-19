int cantidadProductos;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese la cantidad de productos a comprar: ");
    string entrada = Console.ReadLine();
    correcto = int.TryParse(entrada, out cantidadProductos);
    if (!correcto || cantidadProductos <= 0)
    {
        correcto = false;
        Console.WriteLine("Ingrese un numero entero positivo");
        Console.ReadKey();
    }
} while (!correcto);
for (int i = 0; i < cantidadProductos; i++)
{
    Console.WriteLine($"Ingrese el nombre del producto #{i + 1}: ");
    string nombre = Console.ReadLine();
}
Console.Clear();
Console.WriteLine("Y eso es todo, datos registrados... bye");