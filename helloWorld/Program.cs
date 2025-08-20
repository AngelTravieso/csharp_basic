// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Tipos de datos
// int
// double

// Area de un rectangulo
double ladoA; // Declaracion de variables
double ladoB;
double resultado;

Console.WriteLine("Calcula el area de un rectangulo");
Console.Write("Ingrese el valor del lado A: ");
//ladoA = Convert.ToInt32(Console.ReadLine());
ladoA = Convert.ToDouble(Console.ReadLine());
Console.Write("Calcula el valor del lado B: ");
ladoB = Convert.ToDouble(Console.ReadLine());

resultado = ladoA * ladoB;

Console.WriteLine("El resultado es " + resultado);