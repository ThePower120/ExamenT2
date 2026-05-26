Console.Write("¿Cuántas notas deseas ingresar? ");
int numNotas = int.Parse(Console.ReadLine());

int contador = 0;
int sumaNotas = 0;
int notaMaxima = -1; 
int notaMinima = 21;

while (contador < numNotas)
{
    Console.Write($"Ingresa la nota {contador + 1}: ");
    int notaActual = int.Parse(Console.ReadLine());
    while (notaActual < 0 || notaActual > 20)
    {
        Console.WriteLine("Nota inválida, ingresa entre 0 y 20.");
        Console.Write($"Ingresa la nota {contador + 1}: ");
        notaActual = int.Parse(Console.ReadLine());
    }
    sumaNotas = sumaNotas + notaActual;
    if (notaActual > notaMaxima)
    {
        notaMaxima = notaActual;
    }
    if (notaActual < notaMinima)
    {
        notaMinima = notaActual;
    }
    contador++; 
}
double promedio = 0;
CalcularEstadisticas(numNotas, sumaNotas, ref promedio);

Console.WriteLine("\n--- Reporte del Salón ---");
Console.WriteLine($"Promedio : {promedio:F2}");
Console.WriteLine($"Nota máxima : {notaMaxima}");
Console.WriteLine($"Nota mínima : {notaMinima}");

void CalcularEstadisticas(int totalNotas, int suma, ref double prom)
{
    prom = (double)suma / totalNotas;
}