Console.Write("¿Cuántas notas deseas ingresar? ");
int numNotas = int.Parse(Console.ReadLine());

int contador = 0;
int sumaNotas = 0;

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
    
    contador++; 
}