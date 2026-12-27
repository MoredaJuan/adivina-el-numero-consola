Random random= new Random();
int numero=random.Next(1,101);
int numeroElegido;
Console.WriteLine(numero);
Console.WriteLine("estoy pensado un numero entre el 1 y el 100, tienes 7 intentos para adivinar");
for(int intentos=7;intentos>0;intentos--)
{
    Console.Write("adivina: ");
    while(!int.TryParse(Console.ReadLine(), out numeroElegido)|| numeroElegido<1|| numeroElegido>100)
    {
        Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
    }
    if(numeroElegido==numero)
    {
        Console.WriteLine($"adivinaste, estaba pensando en el {numero}");
        intentos=-1;

    }
    else if(numeroElegido<numero)
    {
        Console.WriteLine($"el numero es mayor que {numeroElegido}");
    }
    else
    {
        Console.WriteLine($"el numero es menor que {numeroElegido}");
    }
}



