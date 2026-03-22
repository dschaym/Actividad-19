double nota;
bool correcto;
do
{
    Console.Clear();
    Console.Write("Ingrese la nota del estudiante: ");
    correcto = double.TryParse(Console.ReadLine(), out nota);
    if (!correcto || nota < 0 || nota > 100)
    {
        correcto = false;
        Console.WriteLine("Ingrese una nota entre 0 - 100");
    } Console.ReadKey();
} while (!correcto);
if (nota >= 60)
{
    Console.WriteLine($"Nota {nota} Aprobado");
}
else
{
    Console.WriteLine($"Nota {nota} Reprobado");
}