//UN PROGRAMA QUE PIDA AL USUARIO n CANTIDAD DE NÚMEROS ENTEROS E IMPRIMA ESOS NÚMEROS Y DIGA CUÁNTOS
//NÚMEROS SE USARON

// Le preguntamos al usuario cuantos números quiere almacenar
Console.Write("´¿Cuántos números enteros quieres almacenar?> ");
int tam = int.Parse(Console.ReadLine());


// Creamos un arreglo de ints de tamaño tam

int[] numeros = new int[tam];

// Le pedimos al usuario que ingrese los números en el arreglo
for(int i = 0; i < numeros.Length; i++)
{
    Console.Write("Escribe el valor " + (i + 1) + "> ");
    numeros[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("Los datos del arreglo son: ");
for(int k = 0; k < numeros.Length; k++)
{
    Console.WriteLine(numeros[k]);
}
Console.WriteLine("El tamaño del arreglo es: " + numeros.Length);
