int edad;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese su edad: ");
    correcto = int.TryParse(Console.ReadLine(), out edad);
    if (correcto)
    {
        if (edad < 0 || edad > 110)
        {
            correcto = false;
            Console.WriteLine("Edad no valida");
        }
    }
    Console.ReadKey();
} while (!correcto);
Console.Clear();
Console.WriteLine($"Edad valida, usted tiene {edad} años");