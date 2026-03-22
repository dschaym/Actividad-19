int nacimiento;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese el año de su nacimiento: ");
    correcto = int.TryParse(Console.ReadLine(), out nacimiento);
    if (correcto)
    {
        if (nacimiento < 1900 || nacimiento > 2027)
        {
            correcto = false;
            Console.WriteLine("Ingrese un año válido");
        }
    }Console.ReadKey(); 
} while (!correcto);
Console.ReadKey();
Console.WriteLine("Año válido");
