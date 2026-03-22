double numero;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese un número (no negativo): ");
    string entrada = Console.ReadLine();
    correcto = double.TryParse(entrada, out numero);
    if (!correcto || numero < 0)
    {
        correcto = false;
        Console.WriteLine("Debe ingresar un número válido y no negativo.");
        Console.ReadKey();
    }
} while (!correcto);
double raiz = numero*numero;
Console.Clear();
Console.WriteLine($"La raíz cuadrada de {numero} es {raiz}");
Console.ReadKey();