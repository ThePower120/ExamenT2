Console.Write("¿Cuántas notas deseas ingresar? ");
int numNotas = int.Parse(Console.ReadLine());

int contador = 0;
int sumaNotas = 0;
int notaMaxima = -1; 
int notaMinima = 21;
int aprobadosEnBucle = 0;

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
    if (notaActual >= 12)
    {
        aprobadosEnBucle++;
    }
    contador++; 
}
double promedio = 0;
CalcularEstadisticas(numNotas, sumaNotas, ref promedio);

Console.WriteLine("\n--- Reporte del Salón ---");
Console.WriteLine($"Promedio : {promedio:F2}");
Console.WriteLine($"Nota máxima : {notaMaxima}");
Console.WriteLine($"Nota mínima : {notaMinima}");
int totalAprobados = ObtenerTotalAprobados(aprobadosEnBucle);
int totalDesaprobados = numNotas - totalAprobados;
double porcentajeAprobados = ((double)totalAprobados / numNotas) * 100;
double porcentajeDesaprobados = ((double)totalDesaprobados / numNotas) * 100;
Console.WriteLine();
Console.WriteLine($"Aprobados : {totalAprobados} ({porcentajeAprobados:F2}%)");
Console.WriteLine($"Desaprobados : {totalDesaprobados} ({porcentajeDesaprobados:F2}%)");
if (porcentajeDesaprobados > 75.0)
{
    Console.WriteLine("\n¡ALERTA!: El porcentaje de desaprobados es crítico y supera el 75% del salón.");
}
void CalcularEstadisticas(int totalNotas, int suma, ref double prom)
{
    prom = (double)suma / totalNotas;
}
int ObtenerTotalAprobados(int conteo)
{
    int resultado = conteo;
    return resultado;
}