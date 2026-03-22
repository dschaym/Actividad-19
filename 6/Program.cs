DateTime fecha;
bool correcto;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese la fecha: ");
    string entrada = Console.ReadLine();
    correcto = DateTime.TryParse(entrada, out fecha);
    if (!correcto)
    {
        Console.WriteLine("Fecha incorrecta");
    }
    Console.ReadKey();
} while (!correcto);
Console.Clear();
Console.WriteLine("Fecha valida " + fecha.ToShortDateString());