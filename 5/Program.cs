int numero;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese un numero para saber si es par o impar: ");
    string entrada = Console.ReadLine();
    correcto = int.TryParse(entrada, out numero);
    if (!correcto)
    {
        Console.WriteLine("Ingrese un numero entero");
        Console.ReadKey();
    }
} while (!correcto);
Console.Clear();
bool esPar = (numero%2 ==0);
if (esPar)
{
    Console.WriteLine($"El numero {numero} es par");
}
else
{
    Console.WriteLine($"El numero {numero} es impar");
}