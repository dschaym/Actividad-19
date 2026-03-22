int estudiantes;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese la cantidad de estudiantes: ");
    correcto = int.TryParse(Console.ReadLine(), out estudiantes);
    if (correcto)
    {
        if (estudiantes < 0)
        {
            correcto = false;
            Console.WriteLine("Ingrese cantidades positivas");
        }
    }
    Console.ReadKey();
} while (!correcto);
{
    Console.WriteLine("Cantidad de estudiantes valida");
}