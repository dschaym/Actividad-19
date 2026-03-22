double salario;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese su salario: ");
    correcto = double.TryParse(Console.ReadLine(), out salario);
    if (correcto)
    {
        if (salario <= 0)
        {
            correcto = false;
            Console.WriteLine("Salario no válido ¿Qué, no le pagan?");
            Console.ReadKey();
        }
    }
} while (!correcto);
Console.Clear();
Console.WriteLine($"Su salario es válido y gana Q{salario}");